# Builds assets\app.ico from the waving silver-haired character in assets\characters.png.
# Sheet = one column per character x 5 rows (0.3.2). Column 1 (0-based) = silver hair, row 1 = waving pose.
param(
    [string]$Sheet = (Join-Path $PSScriptRoot '..\assets\characters.png'),
    [string]$Out = (Join-Path $PSScriptRoot '..\assets\app.ico')
)
$ErrorActionPreference = 'Stop'
Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition @'
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
public static class IconMaker {
    static Bitmap Scale(Bitmap src, int size) {
        var b = new Bitmap(size, size, PixelFormat.Format32bppArgb);
        using (var g = Graphics.FromImage(b)) {
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.SmoothingMode = SmoothingMode.HighQuality;
            g.Clear(Color.Transparent);
            g.DrawImage(src, new Rectangle(0, 0, size, size));
        }
        return b;
    }
    static byte[] Dib(Bitmap b) {
        int w = b.Width, h = b.Height;
        var ms = new MemoryStream(); var bw = new BinaryWriter(ms);
        bw.Write(40); bw.Write(w); bw.Write(h * 2); bw.Write((short)1); bw.Write((short)32);
        bw.Write(0); bw.Write(0); bw.Write(0); bw.Write(0); bw.Write(0); bw.Write(0);
        var data = b.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
        try {
            var row = new byte[w * 4];
            for (int y = h - 1; y >= 0; y--) {
                System.Runtime.InteropServices.Marshal.Copy(new IntPtr(data.Scan0.ToInt64() + (long)y * data.Stride), row, 0, row.Length);
                bw.Write(row);
            }
        } finally { b.UnlockBits(data); }
        int maskRow = ((w + 31) / 32) * 4;
        bw.Write(new byte[maskRow * h]);
        return ms.ToArray();
    }
    public static void Make(string sheet, string output, int x, int y, int side) {
        using (var full = new Bitmap(sheet))
        using (var crop = full.Clone(new Rectangle(x, y, side, side), PixelFormat.Format32bppArgb)) {
            int[] sizes = { 256, 64, 48, 32, 24, 16 };
            var images = new List<byte[]>();
            foreach (int s in sizes) {
                using (var scaled = Scale(crop, s)) {
                    if (s == 256) { var ms = new MemoryStream(); scaled.Save(ms, ImageFormat.Png); images.Add(ms.ToArray()); }
                    else images.Add(Dib(scaled));
                }
            }
            using (var fs = new FileStream(output, FileMode.Create))
            using (var bw = new BinaryWriter(fs)) {
                bw.Write((short)0); bw.Write((short)1); bw.Write((short)sizes.Length);
                int offset = 6 + 16 * sizes.Length;
                for (int i = 0; i < sizes.Length; i++) {
                    bw.Write((byte)(sizes[i] >= 256 ? 0 : sizes[i])); bw.Write((byte)(sizes[i] >= 256 ? 0 : sizes[i]));
                    bw.Write((byte)0); bw.Write((byte)0); bw.Write((short)1); bw.Write((short)32);
                    bw.Write(images[i].Length); bw.Write(offset); offset += images[i].Length;
                }
                foreach (var img in images) bw.Write(img);
            }
        }
    }
}
'@
# Cell = 362 px. Column 1, row 1 starts at (362, 362). Square around the head and the raised hand.
[IconMaker]::Make((Resolve-Path $Sheet).Path, [IO.Path]::GetFullPath($Out), 362 + 36, 362 + 4, 300)
Write-Output "Wrote $Out"
