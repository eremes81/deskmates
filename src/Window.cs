using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DeskMates {
    public sealed class StudioWindow : Form {
        // Layout is drawn in logical pixels. One desk = 220 wide; the scene keeps a 20 px margin on each side.
        // 4 desks = 920, the 0.1 size. Dragging the left or right edge snaps the width to whole desks.
        public const int SlotWidth = 220, SceneMargin = 20, MinSlots = 3, MaxSlotsCap = 12, BaseWidth = 920;
        // Sprite sheet rows: work, raised hand, rest, then (0.3.2) the permission request in two frames,
        // then (0.3.6) chatting with the desk on the left and with the desk on the right.
        public const int AtlasRows = 7, RowWork = 0, RowHand = 1, RowRest = 2, RowPermission = 3, RowTalkLeft = 5, RowTalkRight = 6;
        static readonly Color TalkOrange = Color.FromArgb(247,148,40);
        const float CompactScale = 0.8f;

        readonly Monitor monitor;
        readonly Settings settings;
        readonly bool persist;
        List<Session> live = new List<Session>();
        List<Session> demo = Monitor.DemoSessions();
        readonly Dictionary<string,int> identities = new Dictionary<string,int>();
        readonly Random random = new Random();
        int[] demoFaces = new int[0];
        readonly Image forest, atlas;
        readonly ImageAttributes seamless = new ImageAttributes();
        Bitmap backdrop; float backdropWidth, backdropScale;
        readonly Timer animation = new Timer { Interval=90 };
        readonly Timer poll = new Timer { Interval=3000 };
        readonly Button mode, pin, size, close, previous, next;
        readonly ToolTip tip = new ToolTip { InitialDelay=400, ReshowDelay=150, AutoPopDelay=12000 };
        Font normalButtonFont=new Font(L10n.FontName,11,FontStyle.Regular,GraphicsUnit.Pixel);
        Font compactButtonFont=new Font(L10n.FontName,9,FontStyle.Regular,GraphicsUnit.Pixel);
        readonly List<Font> retiredFonts=new List<Font>(); // fonts replaced by a language change, freed with the window
        ContextMenuStrip menu;
        bool preview, compact, scanning, resourcesDisposed, offscreenTest;
        int page, selected, frame, slots=4, characters=4; // characters = columns in the sprite sheet (AtlasRows rows)
        string selectedKey="", notice="";
        DateTime noticeUntil=DateTime.MinValue;
        float scale=1;
        [DllImport("user32.dll")] static extern bool ReleaseCapture();
        [DllImport("user32.dll")] static extern IntPtr SendMessage(IntPtr hwnd,int msg,IntPtr wparam,IntPtr lparam);
        [StructLayout(LayoutKind.Sequential)] struct RECT { public int Left, Top, Right, Bottom; }

        // 0.3: each new session gets a random character, chosen among the characters no live session is using.
        // Repeats happen only when every character is already on screen. The choice lasts while the app runs.
        public static int PickCharacter(Random rng,int count,ICollection<int> used) {
            var free=Enumerable.Range(0,count).Where(i=>!used.Contains(i)).ToList();
            if(free.Count==0) free=Enumerable.Range(0,count).ToList();
            return free[rng.Next(free.Count)];
        }
        static int[] Shuffled(Random rng,int count) {
            var a=Enumerable.Range(0,count).ToArray();
            for(int i=a.Length-1;i>0;i--) { int j=rng.Next(i+1); int t=a[i]; a[i]=a[j]; a[j]=t; }
            return a;
        }
        public static int CharacterCount(int sheetWidth,int sheetHeight) { return Math.Max(1,(int)Math.Round(sheetWidth/(sheetHeight/(float)AtlasRows))); }
        // Which sheet row a state is drawn from. The permission request swaps its two frames about twice a second
        // (the paper is held up, then raised), and stays on the first frame when Windows animations are turned off.
        public static int RowFor(Phase state,int frame,int identity,bool animate) {
            if(state==Phase.Approval) return RowPermission+(animate && ((frame/6+identity)%2==1)?1:0);
            if(state==Phase.Done || state==Phase.NeedsInput) return RowHand;
            if(state==Phase.Idle || state==Phase.Interrupted) return RowRest;
            return RowWork;
        }
        // 0.3.6: two desks messaging each other turn toward each other (talk = -1 partner on the left, +1 on the right).
        // Waiting for the user (a permission prompt or a question) still shows its own pose: that is what the desk is for.
        public static int PoseRow(Phase state,int frame,int identity,bool animate,int talk) {
            if(talk!=0 && state!=Phase.Approval && state!=Phase.NeedsInput) return talk<0?RowTalkLeft:RowTalkRight;
            return RowFor(state,frame,identity,animate);
        }
        // Which desks on the current page talk to each other: pairs of slot indexes, the left one first.
        public static List<KeyValuePair<int,int>> TalkPairs(IList<Session> onPage) {
            var at=new Dictionary<string,int>(); for(int i=0;i<onPage.Count;i++) at[onPage[i].Key]=i;
            var pairs=new List<KeyValuePair<int,int>>();
            for(int i=0;i<onPage.Count;i++) {
                var mates=new List<string>(onPage[i].Partners); if(onPage[i].Partner.Length>0) mates.Add(onPage[i].Partner);
                foreach(string mate in mates) {
                    int j; if(!at.TryGetValue(mate,out j) || j==i) continue;
                    var p=new KeyValuePair<int,int>(Math.Min(i,j),Math.Max(i,j)); if(!pairs.Contains(p)) pairs.Add(p);
                }
            }
            return pairs;
        }
        public static int LogicalWidthFor(int desks) { return SceneMargin*2+desks*SlotWidth; }
        public static int SlotsForWidth(int pixels,float zoom,int max) {
            int n=(int)Math.Round((pixels/zoom-SceneMargin*2)/(float)SlotWidth);
            return Math.Max(MinSlots,Math.Min(Math.Max(MinSlots,max),n));
        }
        public static int MaxSlotsFor(int screenPixels,float zoom) {
            int n=(int)Math.Floor((screenPixels/zoom-SceneMargin*2)/(float)SlotWidth);
            return Math.Max(MinSlots,Math.Min(MaxSlotsCap,n));
        }
        float W { get { return LogicalWidthFor(slots); } }
        float H { get { return compact?355f:430f; } }
        float Dx { get { return W-BaseWidth; } }
        int Px(float v) { return (int)Math.Round(v*scale); }
        int ScreenMaxSlots { get { return MaxSlotsFor(Screen.FromRectangle(Bounds).WorkingArea.Width,scale); } }

        public StudioWindow(Monitor source,bool demoMode) : this(source,demoMode,Settings.Load(),true) { }
        public StudioWindow(Monitor source,bool demoMode,Settings prefs,bool remember) {
            monitor=source; preview=demoMode; settings=prefs; persist=remember;
            Text=L10n.T("app.window_title"); AccessibleName=Text;
            FormBorderStyle=FormBorderStyle.None; StartPosition=FormStartPosition.Manual;
            AutoScaleMode=AutoScaleMode.None; BackColor=Color.FromArgb(16,36,58);
            DoubleBuffered=true; KeyPreview=true; TopMost=settings.TopMost;
            compact=settings.Compact; scale=compact?CompactScale:1f;
            slots=Math.Max(MinSlots,Math.Min(MaxSlotsFor(Screen.PrimaryScreen.WorkingArea.Width,scale),settings.Slots));
            ClientSize=new Size(Px(W),Px(H));
            try { Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch(Exception) { }
            seamless.SetWrapMode(WrapMode.TileFlipXY);
            forest=LoadAsset("forest.png");
            atlas=LoadAsset("characters.png");
            characters=CharacterCount(atlas.Width,atlas.Height);
            demoFaces=Shuffled(random,characters);
            mode=AddButton(L10n.T("ui.mode.preview"),()=>{ preview=!preview; if(preview) demoFaces=Shuffled(random,characters); page=selected=0; selectedKey=""; UpdateButtons(); Invalidate(); });
            pin=AddButton(L10n.T("ui.pin.on"),()=>{ TopMost=!TopMost; UpdateButtons(); Remember(); });
            size=AddButton(L10n.T("ui.size.small"),()=>{
                compact=!compact; scale=compact?CompactScale:1f; slots=Math.Min(slots,ScreenMaxSlots);
                ClientSize=new Size(Px(W),Px(H)); FitScreen(); LayoutButtons(); UpdateButtons(); Invalidate(); Remember();
            });
            close=AddButton("×",()=>Close());
            previous=AddButton("‹",()=>ChangePage(-1));
            next=AddButton("›",()=>ChangePage(1));
            ApplyTexts();
            menu=new ContextMenuStrip(); menu.Opening+=(s,e)=>FillMenu(); ContextMenuStrip=menu;
            animation.Tick+=(s,e)=>{
                if(WindowState!=FormWindowState.Minimized) { frame++; Invalidate(new Rectangle(0,(int)(60*scale),Width,(int)(292*scale))); }
                if(noticeUntil!=DateTime.MinValue && DateTime.UtcNow>noticeUntil) { noticeUntil=DateTime.MinValue; Invalidate(); }
            };
            poll.Tick+=(s,e)=>RefreshSessions();
            Shown+=(s,e)=>{ RefreshSessions(); animation.Start(); poll.Start(); };
            Resize+=(s,e)=>Resized();
            ResizeEnd+=(s,e)=>Remember();
            MouseDown+=MousePress; MouseMove+=TrackPointer; MouseClick+=MouseClicked;
            KeyDown+=KeysPressed;
            var saved=new Rectangle(settings.X,settings.Y,Width,Height);
            if(settings.X!=Int32.MinValue && settings.Y!=Int32.MinValue && Screen.AllScreens.Any(sc=>sc.WorkingArea.IntersectsWith(saved))) Location=saved.Location;
            else { Rectangle area=Screen.PrimaryScreen.WorkingArea; Location=new Point(area.Right-Width-24,area.Bottom-Height-24); }
            FitScreen(); LayoutButtons(); UpdateButtons();
        }
        static Image LoadAsset(string name) {
            // Since 0.2 the pictures are embedded in the executable; a loose assets folder still works as a fallback.
            using(Stream s=typeof(StudioWindow).Assembly.GetManifestResourceStream("DeskMates.assets."+name)) {
                if(s!=null) using(var img=Image.FromStream(s)) return new Bitmap(img);
            }
            using(var img=Image.FromFile(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"assets",name))) return new Bitmap(img);
        }
        Button AddButton(string label,Action action) {
            var b=new Button { Text=label,FlatStyle=FlatStyle.Flat,BackColor=Color.FromArgb(25,52,76),ForeColor=Color.FromArgb(229,240,247),TabStop=true,Cursor=Cursors.Hand,UseVisualStyleBackColor=false };
            b.FlatAppearance.BorderSize=0; b.FlatAppearance.MouseOverBackColor=Color.FromArgb(43,81,109); b.FlatAppearance.MouseDownBackColor=Color.FromArgb(55,97,126);
            b.Click+=(s,e)=>action(); Controls.Add(b); return b;
        }
        void Place(Button b,float x,float y,float w,float h) {
            b.SetBounds((int)(x*scale),(int)(y*scale),(int)(w*scale),(int)(h*scale));
            // WinForms may retain a font during layout/paint. Keep both sizes alive for the window lifetime.
            b.Font=compact?compactButtonFont:normalButtonFont;
        }
        void Resized() {
            if(mode==null) return;
            int n=SlotsForWidth(ClientSize.Width,scale,MaxSlotsCap);
            if(n!=slots) { slots=n; ClampPage(); }
            LayoutButtons(); UpdateButtons(); Invalidate();
        }
        void LayoutButtons() {
            if(mode==null) return;
            float dx=Dx;
            Place(mode,500+dx,16,124,28); Place(pin,632+dx,16,102,28); Place(size,742+dx,16,64,28); Place(close,868+dx,14,32,30);
            Place(previous,816+dx,16,23,28); Place(next,841+dx,16,23,28);
            using(var path=Rounded(new RectangleF(0,0,Width,Height),16*scale)) { var old=Region; Region=new Region(path); if(old!=null) old.Dispose(); }
        }
        void FitScreen() {
            if(offscreenTest) return;
            Rectangle r=Screen.FromRectangle(Bounds).WorkingArea;
            Left=Math.Max(r.Left,Math.Min(Left,r.Right-Width)); Top=Math.Max(r.Top,Math.Min(Top,r.Bottom-Height));
        }
        void SetSlots(int n) {
            n=Math.Max(MinSlots,Math.Min(ScreenMaxSlots,n)); if(n==slots) return;
            int right=Right;
            ClientSize=new Size(Px(LogicalWidthFor(n)),Px(H));
            Left=right-Width; // keep the right edge: the window starts docked at the bottom right
            FitScreen(); Remember();
        }
        void Remember() {
            if(!persist) return;
            settings.Slots=slots; settings.Compact=compact; settings.TopMost=TopMost;
            if(WindowState==FormWindowState.Normal) { settings.X=Left; settings.Y=Top; }
            settings.Save();
        }
        protected override void WndProc(ref Message m) {
            const int WM_NCHITTEST=0x84, WM_SIZING=0x214, HTCLIENT=1, HTLEFT=10, HTRIGHT=11;
            if(m.Msg==WM_NCHITTEST) {
                base.WndProc(ref m);
                if(m.Result.ToInt64()==HTCLIENT && WindowState==FormWindowState.Normal) {
                    long lp=m.LParam.ToInt64();
                    Point p=PointToClient(new Point((short)(lp&0xFFFF),(short)((lp>>16)&0xFFFF)));
                    int grip=Math.Max(6,Px(10));
                    if(p.X<grip) m.Result=(IntPtr)HTLEFT;
                    else if(p.X>=ClientSize.Width-grip) m.Result=(IntPtr)HTRIGHT;
                }
                return;
            }
            if(m.Msg==WM_SIZING) {
                var r=(RECT)Marshal.PtrToStructure(m.LParam,typeof(RECT));
                int edge=m.WParam.ToInt32();
                int width=Px(LogicalWidthFor(SlotsForWidth(r.Right-r.Left,scale,ScreenMaxSlots)));
                if(edge==1 || edge==4 || edge==7) r.Left=r.Right-width; else r.Right=r.Left+width;
                r.Bottom=r.Top+Height;
                Marshal.StructureToPtr(r,m.LParam,false);
                m.Result=(IntPtr)1; return;
            }
            base.WndProc(ref m);
        }
        List<Session> Sessions { get { return preview ? demo : live; } }
        int PageCount { get { return Math.Max(1,(Sessions.Count+slots-1)/slots); } }
        void ClampPage() { page=Math.Max(0,Math.Min(PageCount-1,page)); if(selected>=slots) selected=0; }
        void UpdateButtons() {
            mode.Text=preview?L10n.T("ui.mode.live"):L10n.T("ui.mode.preview");
            pin.Text=TopMost?L10n.T("ui.pin.on"):L10n.T("ui.pin.off");
            size.Text=compact?L10n.T("ui.size.large"):L10n.T("ui.size.small");
            previous.Enabled=page>0; next.Enabled=(page+1)*slots<Sessions.Count;
        }
        void ChangePage(int offset) { page=Math.Max(0,Math.Min(PageCount-1,page+offset)); selected=0; selectedKey=""; UpdateButtons(); Invalidate(); }
        async void RefreshSessions() {
            if(scanning || IsDisposed) return; scanning=true;
            try {
                var list=await Task.Run(()=>monitor.Scan(DateTime.UtcNow));
                if(IsDisposed) return;
                live=list;
                var used=new HashSet<int>(list.Where(i=>identities.ContainsKey(i.Key)).Select(i=>identities[i.Key]));
                foreach(var item in list) if(!identities.ContainsKey(item.Key)) { int face=PickCharacter(random,characters,used); identities[item.Key]=face; used.Add(face); }
                ClampPage();
                if(selectedKey.Length>0 && !preview) { int i=live.FindIndex(s=>s.Key==selectedKey); if(i>=0) { page=i/slots; selected=i%slots; } }
                UpdateButtons(); Invalidate();
            } catch { monitor.Health=L10n.T("ui.health.read_fail"); monitor.HealthBad=true; } finally { scanning=false; }
        }
        void ApplyTexts() {
            Text=L10n.T("app.window_title"); AccessibleName=Text;
            close.AccessibleName=L10n.T("ui.close.name");
            previous.AccessibleName=L10n.T("ui.prev.name");
            next.AccessibleName=L10n.T("ui.next.name");
            tip.SetToolTip(mode,L10n.T("tip.mode"));
            tip.SetToolTip(pin,L10n.T("tip.pin"));
            tip.SetToolTip(size,L10n.T("tip.size"));
            tip.SetToolTip(previous,L10n.T("tip.prev"));
            tip.SetToolTip(next,L10n.T("tip.next"));
        }
        // Right-click menu: the display language can be changed at any time, not only in the installer.
        void FillMenu() {
            menu.Items.Clear();
            var root=new ToolStripMenuItem(L10n.T("ui.menu.language"));
            foreach(string code in L10n.Languages) {
                string c=code;
                var item=new ToolStripMenuItem(L10n.NameOf(c)) { Checked=c==L10n.Lang };
                item.Click+=(s,e)=>ChangeLanguage(c);
                root.DropDownItems.Add(item);
            }
            menu.Items.Add(root);
        }
        void ChangeLanguage(string code) {
            if(code==L10n.Lang) return;
            L10n.Set(code);
            if(persist) { settings.Language=code; settings.Save(); }
            retiredFonts.Add(normalButtonFont); retiredFonts.Add(compactButtonFont);
            normalButtonFont=new Font(L10n.FontName,11,FontStyle.Regular,GraphicsUnit.Pixel);
            compactButtonFont=new Font(L10n.FontName,9,FontStyle.Regular,GraphicsUnit.Pixel);
            demo=Monitor.DemoSessions(); monitor.ResetCache();
            ApplyTexts(); LayoutButtons(); UpdateButtons(); RefreshSessions(); Invalidate();
            ShowNotice(L10n.F("ui.notice.language",L10n.NameOf(code)));
        }
        int SlotAt(float x,float y) {
            if(y<64 || y>=352 || x<SceneMargin) return -1;
            int i=(int)((x-SceneMargin)/SlotWidth);
            return i>=0 && i<slots && page*slots+i<Sessions.Count ? i : -1;
        }
        void MousePress(object sender,MouseEventArgs e) {
            float x=e.X/scale,y=e.Y/scale;
            if(e.Button==MouseButtons.Left && y<58) { ReleaseCapture(); SendMessage(Handle,0xA1,(IntPtr)2,IntPtr.Zero); return; }
            if(e.Button==MouseButtons.Left) {
                int i=SlotAt(x,y);
                if(i>=0) { selected=i; selectedKey=Sessions[page*slots+i].Key; if(preview) CycleDemo(page*slots+i); Invalidate(); }
            }
        }
        void MouseClicked(object sender,MouseEventArgs e) {
            if(e.Button!=MouseButtons.Left || preview) return;
            int i=SlotAt(e.X/scale,e.Y/scale);
            if(i>=0) Navigate(Sessions[page*slots+i]);
        }
        void Navigate(Session s) {
            string message;
            try { message=Navigator.Open(s); } catch(Exception ex) { message=L10n.F("ui.nav.fail",ex.Message); }
            ShowNotice(message);
        }
        void ShowNotice(string text) {
            notice=text??""; noticeUntil=notice.Length>0?DateTime.UtcNow.AddSeconds(6):DateTime.MinValue; Invalidate();
        }
        string Notice { get { return noticeUntil>DateTime.UtcNow ? notice : ""; } }
        string hover="";
        void TrackPointer(object sender,MouseEventArgs e) {
            int i=SlotAt(e.X/scale,e.Y/scale);
            string text="";
            if(i>=0) {
                var s=Sessions[page*slots+i]; text=s.Title+"\n"+s.Provider+" · "+Label(s.State)+"\n"+s.Evidence;
                if(s.Directory.Length>0) text+="\n"+s.Directory;
                if(s.Partner.Length>0) { var mate=Sessions.FirstOrDefault(x=>x.Key==s.Partner); if(mate!=null) text+="\n"+L10n.F("ui.talking",mate.Title); }
                string hint=Navigator.Hint(s); if(hint.Length>0) text+="\n"+hint;
            }
            if(text!=hover) { tip.SetToolTip(this,text); hover=text; }
            Cursor=text.Length>0?Cursors.Hand:Cursors.Default;
        }
        void CycleDemo(int index) {
            if(index<0 || index>=demo.Count) return;
            Phase[] states={Phase.Working,Phase.Done,Phase.Idle,Phase.Approval,Phase.NeedsInput,Phase.Interrupted,Phase.Unknown};
            var s=demo[index]; int at=Array.IndexOf(states,s.State); s.State=states[(at+1)%states.Length];
            s.Evidence=s.State==Phase.Approval ? L10n.T("demo.evidence_approval") : L10n.T("demo.evidence");
        }
        void KeysPressed(object sender,KeyEventArgs e) {
            bool buttonFocused=Controls.Cast<Control>().Any(c=>c.Focused);
            if(e.KeyCode==Keys.Escape) { WindowState=FormWindowState.Minimized; e.Handled=true; }
            if(e.Control && e.KeyCode==Keys.M) { mode.PerformClick(); e.Handled=true; }
            if(e.Control && e.KeyCode==Keys.Q) { Close(); e.Handled=true; }
            if(e.Control && (e.KeyCode==Keys.Oemplus || e.KeyCode==Keys.Add)) { SetSlots(slots+1); e.Handled=true; }
            if(e.Control && (e.KeyCode==Keys.OemMinus || e.KeyCode==Keys.Subtract)) { SetSlots(slots-1); e.Handled=true; }
            if(!e.Control && (e.KeyCode==Keys.Left || e.KeyCode==Keys.Right)) {
                int limit=Math.Min(slots,Sessions.Count-page*slots); if(limit>0) { selected=(selected+(e.KeyCode==Keys.Left?limit-1:1))%limit; selectedKey=Sessions[page*slots+selected].Key; Invalidate(); }
                e.Handled=true;
            }
            if(e.KeyCode==Keys.Enter && !preview && !buttonFocused) {
                int index=page*slots+selected; if(index<Sessions.Count) Navigate(Sessions[index]);
                e.Handled=true;
            }
            if(e.KeyCode==Keys.Space && preview && !buttonFocused) { CycleDemo(page*slots+selected); Invalidate(); e.Handled=true; }
        }
        public static string Label(Phase s) {
            switch(s) { case Phase.Working:return L10n.T("phase.working"); case Phase.Done:return L10n.T("phase.done"); case Phase.Idle:return L10n.T("phase.idle"); case Phase.NeedsInput:return L10n.T("phase.needsinput"); case Phase.Approval:return L10n.T("phase.approval"); case Phase.Interrupted:return L10n.T("phase.interrupted"); case Phase.Error:return L10n.T("phase.error"); default:return L10n.T("phase.unknown"); }
        }
        static Color Accent(Phase s) {
            if(s==Phase.Working) return Color.FromArgb(33,125,166);
            if(s==Phase.Done) return Color.FromArgb(47,133,106);
            if(s==Phase.NeedsInput || s==Phase.Approval) return Color.FromArgb(182,117,36);
            if(s==Phase.Error) return Color.FromArgb(178,78,81);
            return Color.FromArgb(100,119,139);
        }
        protected override void OnPaint(PaintEventArgs e) {
            base.OnPaint(e); Graphics g=e.Graphics; g.ScaleTransform(scale,scale);
            DrawScene(g);
        }
        // The forest is mirrored tile by tile so a wider window shows no seam; 4 desks look exactly like 0.1.
        Bitmap Backdrop() {
            float w=W;
            if(backdrop!=null && backdropWidth==w && backdropScale==scale) return backdrop;
            if(backdrop!=null) backdrop.Dispose();
            backdrop=new Bitmap(Math.Max(1,Px(w)),Math.Max(1,Px(310)),PixelFormat.Format32bppPArgb);
            using(var g=Graphics.FromImage(backdrop)) {
                g.ScaleTransform(scale,scale); g.InterpolationMode=InterpolationMode.HighQualityBicubic; g.PixelOffsetMode=PixelOffsetMode.HighQuality;
                for(int t=0;t*BaseWidth<w;t++) {
                    float x=t*BaseWidth;
                    PointF[] dest=t%2==0
                        ? new[]{ new PointF(x,0),new PointF(x+BaseWidth,0),new PointF(x,310) }
                        : new[]{ new PointF(x+BaseWidth,0),new PointF(x,0),new PointF(x+BaseWidth,310) };
                    g.DrawImage(forest,dest,new RectangleF(0,0,forest.Width,forest.Height),GraphicsUnit.Pixel,seamless);
                }
                using(var shade=new LinearGradientBrush(new RectangleF(0,0,w,310),Color.FromArgb(0,8,27,51),Color.FromArgb(182,8,27,51),90)) g.FillRectangle(shade,0,0,w,310);
            }
            backdropWidth=w; backdropScale=scale; return backdrop;
        }
        void DrawScene(Graphics g) {
            float w=W, dx=Dx; string note=Notice;
            g.SmoothingMode=SmoothingMode.AntiAlias;
            g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            g.Clear(Color.FromArgb(16,36,58));
            g.InterpolationMode=InterpolationMode.NearestNeighbor;
            g.DrawImage(Backdrop(),new RectangleF(0,52,w,310));
            g.InterpolationMode=InterpolationMode.HighQualityBicubic;
            TextAt(g,L10n.T("app.title"),20,16,164,27,19,Color.FromArgb(240,245,245),FontStyle.Bold,false);
            using(var b=new SolidBrush(preview?Color.FromArgb(241,192,115):Color.FromArgb(121,211,182))) g.FillEllipse(b,178,27,6,6);
            string count=preview?L10n.T("ui.mode.preview"):(scanning && live.Count==0?L10n.T("ui.count.checking"):L10n.F("ui.count.recent",live.Count));
            Color countColor=Color.FromArgb(184,208,227);
            if(compact && note.Length>0) { count=note; countColor=Color.FromArgb(241,214,150); } // compact has no bottom panel
            bool paged=Sessions.Count>slots;
            float countWidth=Math.Min(compact && note.Length>0 ? 640 : 240,(paged?432+dx-4:500+dx-8)-192);
            if(countWidth>=48) TextAt(g,count,192,20,countWidth,21,11,countColor,FontStyle.Regular,false);
            if(paged) TextAt(g,(page+1)+" / "+PageCount,432+dx,20,55,22,11,Color.LightSteelBlue,FontStyle.Regular,true);
            if(Sessions.Count==0) {
                TextAt(g,L10n.T("ui.empty.title"),(w-640)/2,149,640,36,21,Color.White,FontStyle.Bold,true);
                TextAt(g,L10n.T("ui.empty.line1"),(w-680)/2,197,680,26,13,Color.FromArgb(207,228,240),FontStyle.Regular,true);
                TextAt(g,L10n.F("ui.empty.line2",L10n.T("ui.mode.preview")),(w-680)/2,229,680,26,12,Color.FromArgb(207,228,240),FontStyle.Regular,true);
            }
            int countOnPage=Math.Max(0,Math.Min(slots,Sessions.Count-page*slots));
            var pairs=TalkPairs(Sessions.Skip(page*slots).Take(countOnPage).ToList());
            for(int i=0;i<countOnPage;i++) {
                int index=page*slots+i; Session s=Sessions[index]; int identity;
                if(preview) identity=demoFaces.Length>0?demoFaces[index%demoFaces.Length]:index%characters; else if(!identities.TryGetValue(s.Key,out identity)) identity=index%characters;
                // Face the latest partner when it is on this page, otherwise any partner on this page.
                int talk=0; foreach(var p in pairs) { if(p.Key==i) talk=1; else if(p.Value==i) talk=-1; }
                for(int j=0;j<countOnPage;j++) if(j!=i && s.Partner.Length>0 && Sessions[page*slots+j].Key==s.Partner) talk=j<i?-1:1;
                DrawDesk(g,s,SceneMargin+i*SlotWidth,identity,i==selected,talk);
            }
            foreach(var p in pairs) DrawTalkLink(g,SceneMargin+p.Key*SlotWidth,SceneMargin+p.Value*SlotWidth);
            DrawGrips(g,w);
            if(!compact) {
                using(var b=new SolidBrush(Color.FromArgb(16,36,58))) g.FillRectangle(b,0,360,w,70);
                using(var p=new Pen(Color.FromArgb(44,70,91))) g.DrawLine(p,20,360,w-20,360);
                if(countOnPage>0) {
                    int ix=Math.Min(selected,countOnPage-1); Session s=Sessions[page*slots+ix];
                    TextAt(g,s.Title,22,371,w-245,23,12,Color.FromArgb(237,242,245),FontStyle.Bold,false);
                    string evidence=s.Evidence; Color evidenceColor=Color.FromArgb(168,195,214);
                    if(!preview && monitor.HealthBad) evidence=monitor.Health;
                    if(note.Length>0) { evidence=note; evidenceColor=Color.FromArgb(241,214,150); }
                    TextAt(g,evidence,22,397,w-230,21,11,evidenceColor,FontStyle.Regular,false);
                    string age=preview?L10n.T("ui.note.preview_click"):Age(s.Updated);
                    TextAt(g,age,w-223,372,199,23,10,Color.FromArgb(168,195,214),FontStyle.Regular,true);
                    TextAt(g,preview?L10n.T("ui.note.preview_sample"):L10n.T("ui.note.live"),w-204,398,180,20,10,Color.FromArgb(139,170,192),FontStyle.Regular,true);
                } else TextAt(g,note.Length>0?note:monitor.Health,22,385,w-50,24,12,Color.FromArgb(168,195,214),FontStyle.Regular,false);
            }
        }
        static void DrawGrips(Graphics g,float w) {
            using(var p=new Pen(Color.FromArgb(80,214,232,245),2f)) {
                p.StartCap=p.EndCap=LineCap.Round;
                foreach(float x in new[]{5f,9f,w-9f,w-5f}) g.DrawLine(p,x,188,x,228);
            }
        }
        // 0.3.6: an orange dashed arch over the two speech bubbles of desks that are messaging each other.
        // The dashes run from the left desk to the right one while Windows animations are on.
        void DrawTalkLink(Graphics g,float xa,float xb) {
            float a=xa+109, b=xb+109, top=62, y=73;
            using(var path=new GraphicsPath()) {
                path.AddBezier(a,y,a,top,a+12,top,a+26,top);
                path.AddLine(a+26,top,b-26,top);
                path.AddBezier(b-26,top,b-12,top,b,top,b,y);
                using(var p=new Pen(TalkOrange,2.2f)) {
                    p.DashPattern=new[]{2.6f,1.7f};
                    if(SystemInformation.IsMenuAnimationEnabled) p.DashOffset=-(frame%9)*0.48f;
                    g.DrawPath(p,path);
                }
            }
            using(var dot=new SolidBrush(TalkOrange)) { g.FillEllipse(dot,a-3.5f,y-4,7,7); g.FillEllipse(dot,b-3.5f,y-4,7,7); }
        }
        // 0.3.6: a small "..." speech bubble beside the head, on the side of the desk being talked to (left or right),
        // its tail pointing back at the speaker. The dots appear one, two, three in turn while Windows animations are on.
        public static RectangleF ChatBubbleRect(float x,int talk) {
            const float w=50,h=28,top=120;
            return new RectangleF(talk<0?x+6:x+SlotWidth-6-w,top,w,h);
        }
        void DrawChatBubble(Graphics g,float x,int talk,int identity) {
            RectangleF r=ChatBubbleRect(x,talk);
            PointF[] tail=talk<0
                ? new[]{ new PointF(r.Right-17,r.Bottom-1),new PointF(r.Right-5,r.Bottom-1),new PointF(r.Right+5,r.Bottom+10) }
                : new[]{ new PointF(r.Left+17,r.Bottom-1),new PointF(r.Left+5,r.Bottom-1),new PointF(r.Left-5,r.Bottom+10) };
            Color ink=Color.FromArgb(52,56,66);
            using(var fill=new SolidBrush(Color.White)) using(var ring=new Pen(ink,1.6f)) using(var p=Rounded(r,11)) {
                ring.LineJoin=LineJoin.Round;
                g.FillPolygon(fill,tail); g.DrawLine(ring,tail[1],tail[2]); g.DrawLine(ring,tail[2],tail[0]);
                g.FillPath(fill,p); g.DrawPath(ring,p);
                using(var gap=new Pen(Color.White,2.4f)) g.DrawLine(gap,tail[0].X+(talk<0?1.5f:-1.5f),r.Bottom-1,tail[1].X+(talk<0?-1.5f:1.5f),r.Bottom-1); // opens the bubble into its tail
            }
            int shown=SystemInformation.IsMenuAnimationEnabled ? 1+(frame/5+identity)%3 : 3;
            using(var b=new SolidBrush(ink)) for(int i=0;i<shown;i++) g.FillEllipse(b,r.X+r.Width/2-13+i*10,r.Y+r.Height/2-3,6,6);
        }
        void DrawDesk(Graphics g,Session s,float x,int identity,bool chosen,int talk) {
            Color accent=Accent(s.State);
            float bubbleY=73;
            if(chosen) {
                using(var b=new SolidBrush(Color.FromArgb(28,177,220,245))) using(var p=Rounded(new RectangleF(x+6,64,208,288),14)) g.FillPath(b,p);
            }
            using(var shadow=new SolidBrush(Color.FromArgb(55,4,20,36))) using(var p=Rounded(new RectangleF(x+19,bubbleY+3,182,34),15)) g.FillPath(shadow,p);
            using(var fill=new SolidBrush(Color.FromArgb(255,250,240))) using(var p=Rounded(new RectangleF(x+18,bubbleY,182,34),15)) g.FillPath(fill,p);
            if(talk!=0) using(var ring=new Pen(TalkOrange,1.8f)) using(var p=Rounded(new RectangleF(x+18,bubbleY,182,34),15)) g.DrawPath(ring,p);
            using(var b=new SolidBrush(Color.FromArgb(255,250,240))) g.FillPolygon(b,new []{new PointF(x+101,bubbleY+32),new PointF(x+112,bubbleY+42),new PointF(x+119,bubbleY+32)});
            using(var b=new SolidBrush(accent)) g.FillEllipse(b,x+31,bubbleY+13,7,7);
            TextAt(g,s.Provider+" · "+Label(s.State),x+45,bubbleY+6,148,24,12,accent,FontStyle.Bold,true);
            bool animate=SystemInformation.IsMenuAnimationEnabled;
            int row=PoseRow(s.State,frame,identity,animate,talk);
            float sw=atlas.Width/(float)characters,sh=atlas.Height/(float)AtlasRows;
            RectangleF src=new RectangleF(identity*sw,row*sh,sw,sh);
            bool talking=row==RowTalkLeft || row==RowTalkRight;
            float bounce=!animate?0:talking?(float)Math.Sin(frame*.9+identity)*1.1f:s.State==Phase.Working?(float)Math.Sin(frame*.65+identity)*.8f:0;
            RectangleF dest=new RectangleF(x+3,115+bounce,214,214);
            g.DrawImage(atlas,dest,src,GraphicsUnit.Pixel);
            if(talking) DrawChatBubble(g,x,talk,identity);
            // While the paper is raised beside the face the badge would cover it, so the "!" shows on the other frame only.
            // While chatting the gesturing hand is where the check badge would go, so "done" shows only in the bubble.
            if((s.State==Phase.Done && !talking) || (s.State==Phase.Approval && row==RowPermission) || s.State==Phase.NeedsInput) {
                float badgeY=192+(s.State==Phase.Done?0:(float)Math.Sin(frame*.18)*2);
                using(var b=new SolidBrush(Color.FromArgb(255,250,240))) g.FillEllipse(b,x+180,badgeY,27,27);
                if(s.State==Phase.Done) { using(var p=new Pen(accent,3)) { p.StartCap=p.EndCap=LineCap.Round; g.DrawLines(p,new[]{new PointF(x+187,badgeY+13),new PointF(x+192,badgeY+18),new PointF(x+200,badgeY+9)}); } }
                else TextAt(g,s.State==Phase.NeedsInput?"?":"!",x+181,badgeY+1,26,25,20,accent,FontStyle.Bold,true);
            }
            if(s.State==Phase.Working) {
                for(int i=0;i<3;i++) using(var b=new SolidBrush((frame/4)%3==i?Color.FromArgb(227,245,255):Color.FromArgb(85,185,224,244))) g.FillEllipse(b,x+91+i*12,314,4,4);
            }
            TextAt(g,s.Title,x+14,330,194,20,11,Color.FromArgb(231,239,246),FontStyle.Regular,true);
        }
        static string Age(DateTime t) {
            if(t==DateTime.MinValue) return L10n.T("ui.age.unknown");
            TimeSpan d=DateTime.UtcNow-t;
            if(d.TotalSeconds<60) return L10n.T("ui.age.now");
            if(d.TotalMinutes<60) return L10n.F("ui.age.min",(int)d.TotalMinutes);
            return L10n.F("ui.age.hour",(int)d.TotalHours);
        }
        static void TextAt(Graphics g,string text,float x,float y,float w,float h,float pixels,Color c,FontStyle style,bool center) {
            using(var f=new Font(L10n.FontName,pixels,style,GraphicsUnit.Pixel))
            using(var b=new SolidBrush(c))
            using(var format=new StringFormat { Alignment=center?StringAlignment.Center:StringAlignment.Near,LineAlignment=StringAlignment.Center,Trimming=StringTrimming.EllipsisCharacter,FormatFlags=StringFormatFlags.NoWrap }) g.DrawString(text,f,b,new RectangleF(x,y,w,h),format);
        }
        static GraphicsPath Rounded(RectangleF r,float radius) {
            var p=new GraphicsPath(); float d=radius*2;
            p.AddArc(r.X,r.Y,d,d,180,90); p.AddArc(r.Right-d,r.Y,d,d,270,90); p.AddArc(r.Right-d,r.Bottom-d,d,d,0,90); p.AddArc(r.X,r.Bottom-d,d,d,90,90); p.CloseFigure(); return p;
        }
        public void SavePreview(string path,int desks) {
            float oldScale=scale; bool oldCompact=compact, was=preview; int oldSlots=slots;
            scale=1; compact=false; slots=Math.Max(MinSlots,desks); preview=true;
            int w=(int)W; float dx=Dx;
            using(var bitmap=new Bitmap(w,430)) using(var g=Graphics.FromImage(bitmap)) {
                DrawScene(g);
                // Include the native toolbar labels in the exported preview.
                TextAt(g,L10n.T("ui.mode.live"),500+dx,16,124,28,11,Color.White,FontStyle.Regular,true);
                TextAt(g,L10n.T("ui.pin.on"),632+dx,16,102,28,11,Color.White,FontStyle.Regular,true);
                TextAt(g,L10n.T("ui.size.small"),742+dx,16,64,28,11,Color.White,FontStyle.Regular,true);
                TextAt(g,"×",868+dx,14,32,30,17,Color.White,FontStyle.Regular,true);
                bitmap.Save(path,ImageFormat.Png);
            }
            scale=oldScale; compact=oldCompact; preview=was; slots=oldSlots;
        }
        // DeskMates.exe --ui-test <report> <picture prefix>: drives the real window off screen with window messages,
        // without moving the user's mouse.
        public static int RunUiTest(Monitor source,string report,string pictures) {
            var lines=new List<string>(); int failed=0;
            Action<bool,string> check=(ok,name)=>{ lines.Add((ok?"PASS ":"FAIL ")+name); if(!ok) failed++; };
            using(var w=new StudioWindow(source,true,new Settings(),false)) {
                w.offscreenTest=true; w.ShowInTaskbar=false; w.Location=new Point(-6000,-6000);
                w.Show(); w.Location=new Point(-6000,-6000); Application.DoEvents();
                check(w.ClientSize==new Size(920,430) && w.slots==4,"Default window is four desks at 920x430");
                Point left=w.PointToScreen(new Point(0,w.ClientSize.Height/2));
                check(HitTest(w,new Point(left.X+2,left.Y))==10,"Left edge grabs for resizing");
                check(HitTest(w,new Point(left.X+w.ClientSize.Width-3,left.Y))==11,"Right edge grabs for resizing");
                check(HitTest(w,new Point(left.X+w.ClientSize.Width/2,left.Y))==1,"Middle stays a click area");
                RECT o=Sizing(w,2,new RECT { Left=100,Top=100,Right=1250,Bottom=300 });
                check(o.Left==100 && o.Right-o.Left==1140 && o.Bottom-o.Top==w.Height,"Right drag snaps to five desks");
                o=Sizing(w,1,new RECT { Left=100,Top=100,Right=1400,Bottom=300 });
                check(o.Right==1400 && o.Right-o.Left==1360,"Left drag snaps to six desks and keeps the right edge");
                o=Sizing(w,2,new RECT { Left=0,Top=0,Right=300,Bottom=300 });
                check(o.Right-o.Left==700,"Dragging narrower stops at three desks");
                w.ClientSize=new Size(1360,430); Application.DoEvents();
                check(w.slots==6 && !w.next.Enabled,"Six desks show all six preview sessions on one page");
                w.Snapshot(pictures+"-6desks.png");
                w.size.PerformClick(); Application.DoEvents();
                check(w.ClientSize==new Size(1088,284) && w.slots==6,"Compact size keeps six desks");
                w.Snapshot(pictures+"-6desks-compact.png");
                w.size.PerformClick(); Application.DoEvents();
                w.ClientSize=new Size(700,430); Application.DoEvents();
                check(w.slots==3 && w.next.Enabled && w.PageCount==2,"Three desks page the six preview sessions");
                w.next.PerformClick(); Application.DoEvents();
                check(w.page==1 && !w.next.Enabled && w.previous.Enabled,"Next page button moves to the second page");
                w.Snapshot(pictures+"-3desks-page2.png");
                w.Close();
            }
            // 0.3.2: a live Claude session whose registry says a permission prompt is open sits in the permission pose,
            // and the two frames alternate. The registry is a fixture in a test folder that points at this test process.
            string fixture=Path.Combine(Path.GetDirectoryName(Path.GetFullPath(report)),"ui-fixture-"+Guid.NewGuid().ToString("N"));
            string claudeDir=Path.Combine(fixture,"claude"), codexDir=Path.Combine(fixture,"codex");
            Directory.CreateDirectory(Path.Combine(claudeDir,"sessions")); Directory.CreateDirectory(codexDir);
            using(var me=System.Diagnostics.Process.GetCurrentProcess())
                File.WriteAllText(Path.Combine(claudeDir,"sessions",me.Id+".json"),"{\"pid\":"+me.Id+",\"sessionId\":\"ui-permission\",\"cwd\":\"C:\\\\work\\\\demo\",\"procStart\":\""+me.StartTime.ToUniversalTime().ToFileTimeUtc()+"\",\"status\":\"waiting\",\"waitingFor\":\"permission prompt\"}",new System.Text.UTF8Encoding(false));
            using(var w=new StudioWindow(new Monitor(codexDir,claudeDir),false,new Settings(),false)) {
                w.offscreenTest=true; w.ShowInTaskbar=false; w.Location=new Point(-6000,-6000);
                w.Show(); w.Location=new Point(-6000,-6000);
                DateTime until=DateTime.UtcNow.AddSeconds(10);
                while((w.live.Count==0 || w.scanning) && DateTime.UtcNow<until) { Application.DoEvents(); System.Threading.Thread.Sleep(20); }
                w.animation.Stop(); Application.DoEvents();
                check(w.live.Count==1 && w.live[0].State==Phase.Approval,"Live Claude permission prompt reaches the desk as a permission request");
                Func<string,Bitmap> shot=path=>{ w.Invalidate(); Application.DoEvents(); var b=new Bitmap(w.Width,w.Height); w.DrawToBitmap(b,new Rectangle(0,0,w.Width,w.Height)); b.Save(path,ImageFormat.Png); return b; };
                int face; w.identities.TryGetValue(w.live.Count>0?w.live[0].Key:"",out face);
                w.frame=6*face; // RowFor adds the identity, so this frame shows the first permission frame
                using(var first=shot(pictures+"-permission-1.png")) {
                    w.frame=6*face+6;
                    using(var second=shot(pictures+"-permission-2.png")) {
                        bool differ=false;
                        for(int y=w.Px(115);y<w.Px(329) && !differ;y+=2) for(int x=w.Px(SceneMargin);x<w.Px(SceneMargin+SlotWidth) && !differ;x+=2) differ=first.GetPixel(x,y)!=second.GetPixel(x,y);
                        check(differ==SystemInformation.IsMenuAnimationEnabled,"Permission request alternates its two frames"+(SystemInformation.IsMenuAnimationEnabled?"":" (animations are off: holds one frame)"));
                    }
                }
                w.Close();
            }
            // 0.3.6: two live sessions that have just messaged each other face each other under an orange dashed arch.
            string talkRegistry=Path.Combine(claudeDir,"sessions"), talkLogs=Path.Combine(claudeDir,"projects","ui-talk");
            foreach(var f in Directory.GetFiles(talkRegistry)) File.Delete(f);
            Directory.CreateDirectory(talkLogs);
            var utf8=new System.Text.UTF8Encoding(false);
            using(var me=System.Diagnostics.Process.GetCurrentProcess()) {
                string start=me.StartTime.ToUniversalTime().ToFileTimeUtc().ToString();
                foreach(var who in new[]{ new[]{"a","11110000-0000-4000-8000-0000000000aa","세션 가"}, new[]{"b","22220000-0000-4000-8000-0000000000bb","세션 나"} })
                    File.WriteAllText(Path.Combine(talkRegistry,who[0]+".json"),"{\"pid\":"+me.Id+",\"procStart\":\""+start+"\",\"sessionId\":\""+who[1]+"\",\"name\":\""+who[2]+"\",\"cwd\":\"C:\\\\work\\\\demo\",\"status\":\"busy\"}",utf8);
            }
            File.WriteAllText(Path.Combine(talkLogs,"11110000-0000-4000-8000-0000000000aa.jsonl"),"{\"type\":\"assistant\",\"timestamp\":\""+DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ",System.Globalization.CultureInfo.InvariantCulture)
                +"\",\"message\":{\"stop_reason\":\"tool_use\",\"content\":[{\"type\":\"tool_use\",\"name\":\"SendMessage\",\"input\":{\"to\":\"세션 나\",\"message\":\"m\"}}]}}\n",utf8);
            using(var w=new StudioWindow(new Monitor(codexDir,claudeDir),false,new Settings(),false)) {
                w.offscreenTest=true; w.ShowInTaskbar=false; w.Location=new Point(-6000,-6000);
                w.Show(); w.Location=new Point(-6000,-6000);
                DateTime until=DateTime.UtcNow.AddSeconds(10);
                while((w.live.Count<2 || w.scanning) && DateTime.UtcNow<until) { Application.DoEvents(); System.Threading.Thread.Sleep(20); }
                w.animation.Stop(); Application.DoEvents();
                check(w.live.Count==2 && w.live[0].Partner==w.live[1].Key && w.live[1].Partner==w.live[0].Key,"Two live sessions that just messaged each other are paired");
                w.Invalidate(); Application.DoEvents();
                using(var b=new Bitmap(w.Width,w.Height)) {
                    w.DrawToBitmap(b,new Rectangle(0,0,w.Width,w.Height)); b.Save(pictures+"-talk.png",ImageFormat.Png);
                    int orange=0;
                    for(int y=w.Px(56);y<w.Px(70);y++) for(int x=w.Px(SceneMargin+140);x<w.Px(SceneMargin+SlotWidth+80);x++) { Color c=b.GetPixel(x,y); if(c.R>200 && c.G>100 && c.G<190 && c.B<110) orange++; }
                    check(orange>=40,"An orange dashed arch joins their speech bubbles ("+orange+" orange pixels)");
                }
                w.Close();
            }
            try { Directory.Delete(fixture,true); } catch(IOException) { } catch(UnauthorizedAccessException) { }
            lines.Add("TOTAL "+(lines.Count-failed)+" passed, "+failed+" failed");
            File.WriteAllLines(report,lines,System.Text.Encoding.UTF8);
            return failed==0?0:1;
        }
        void Snapshot(string path) {
            using(var b=new Bitmap(Width,Height)) { DrawToBitmap(b,new Rectangle(0,0,Width,Height)); b.Save(path,ImageFormat.Png); }
        }
        static int HitTest(Form f,Point screen) {
            return SendMessage(f.Handle,0x84,IntPtr.Zero,(IntPtr)(((screen.Y&0xFFFF)<<16)|(screen.X&0xFFFF))).ToInt32();
        }
        static RECT Sizing(Form f,int edge,RECT r) {
            IntPtr p=Marshal.AllocHGlobal(Marshal.SizeOf(typeof(RECT)));
            try { Marshal.StructureToPtr(r,p,false); SendMessage(f.Handle,0x214,(IntPtr)edge,p); return (RECT)Marshal.PtrToStructure(p,typeof(RECT)); }
            finally { Marshal.FreeHGlobal(p); }
        }
        protected override void OnFormClosed(FormClosedEventArgs e) {
            animation.Stop(); poll.Stop(); Remember();
            base.OnFormClosed(e);
        }
        protected override void Dispose(bool disposing) {
            base.Dispose(disposing);
            if(disposing && !resourcesDisposed) {
                resourcesDisposed=true;
                animation.Dispose(); poll.Dispose(); tip.Dispose(); forest.Dispose(); atlas.Dispose(); seamless.Dispose();
                if(backdrop!=null) backdrop.Dispose();
                normalButtonFont.Dispose(); compactButtonFont.Dispose();
                foreach(var f in retiredFonts) f.Dispose();
                if(menu!=null) menu.Dispose();
            }
        }
    }
}
