using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;

namespace DeskMates {
    // 0.3.1: user interface text in seven languages. Text lives in assets/strings.json, embedded as
    // "DeskMates.strings.json" in both the app and the installer. A missing text falls back to English, then Korean.
    public static class L10n {
        public static readonly string[] Languages = { "ko", "en", "ja", "th", "id", "zh-Hans", "zh-Hant" };
        static readonly Dictionary<string,string> Names = new Dictionary<string,string> {
            { "ko", "한국어" }, { "en", "English" }, { "ja", "日本語" }, { "th", "ไทย" },
            { "id", "Bahasa Indonesia" }, { "zh-Hans", "简体中文" }, { "zh-Hant", "繁體中文" } };
        // Each language uses the Windows UI font made for its script. GDI+ fills in glyphs of other scripts,
        // so a Korean session title still shows in the Thai or Chinese interface.
        static readonly Dictionary<string,string> Fonts = new Dictionary<string,string> {
            { "ko", "Malgun Gothic" }, { "en", "Segoe UI" }, { "id", "Segoe UI" }, { "ja", "Yu Gothic UI" },
            { "th", "Leelawadee UI" }, { "zh-Hans", "Microsoft YaHei UI" }, { "zh-Hant", "Microsoft JhengHei UI" } };
        static Dictionary<string, Dictionary<string,string>> table;
        static readonly Dictionary<string,bool> installed = new Dictionary<string,bool>();
        static string lang = "ko";

        public static string Lang { get { return lang; } }
        public static string NameOf(string code) { string n; return Names.TryGetValue(code ?? "", out n) ? n : code; }
        public static bool Supported(string code) { return code != null && Languages.Contains(code); }
        public static void Set(string code) { lang = Supported(code) ? code : "en"; }

        public static Dictionary<string, Dictionary<string,string>> Table { get { Load(); return table; } }

        static void Load() {
            if (table != null) return;
            var t = new Dictionary<string, Dictionary<string,string>>();
            using (Stream s = typeof(L10n).Assembly.GetManifestResourceStream("DeskMates.strings.json")) {
                if (s != null) {
                    using (var r = new StreamReader(s, Encoding.UTF8)) {
                        var root = new JavaScriptSerializer { MaxJsonLength = 4 * 1024 * 1024 }.DeserializeObject(r.ReadToEnd()) as Dictionary<string,object>;
                        var strings = root != null && root.ContainsKey("strings") ? root["strings"] as Dictionary<string,object> : null;
                        if (strings != null) {
                            foreach (var kv in strings) {
                                var per = kv.Value as Dictionary<string,object>;
                                if (per == null) continue;
                                t[kv.Key] = per.ToDictionary(p => p.Key, p => Convert.ToString(p.Value, CultureInfo.InvariantCulture));
                            }
                        }
                    }
                }
            }
            table = t;
        }

        public static string T(string key) {
            Load();
            Dictionary<string,string> d; string v;
            if (table.TryGetValue(key, out d)) {
                if (d.TryGetValue(lang, out v) && !String.IsNullOrEmpty(v)) return v;
                if (d.TryGetValue("en", out v) && !String.IsNullOrEmpty(v)) return v;
                if (d.TryGetValue("ko", out v) && !String.IsNullOrEmpty(v)) return v;
            }
            return key;
        }

        public static string F(string key, params object[] args) { return String.Format(CultureInfo.InvariantCulture, T(key), args); }

        // The same text in every language, for example to find a running window whatever language it was opened in.
        public static IEnumerable<string> AllOf(string key) {
            Load();
            Dictionary<string,string> d;
            return table.TryGetValue(key, out d) ? d.Values.Distinct() : Enumerable.Empty<string>();
        }

        public static string Detect() { return Normalize(CultureInfo.CurrentUICulture.Name); }

        public static string Normalize(string cultureName) {
            if (String.IsNullOrEmpty(cultureName)) return "en";
            string n = cultureName.Trim();
            string lower = n.ToLowerInvariant();
            if (lower == "zh" || lower.StartsWith("zh-")) {
                if (lower.Contains("hant") || lower.StartsWith("zh-tw") || lower.StartsWith("zh-hk") || lower.StartsWith("zh-mo")) return "zh-Hant";
                return "zh-Hans";
            }
            string two = lower.Split('-')[0];
            if (two == "in") two = "id"; // old ISO code for Indonesian
            foreach (string code in Languages) if (code == two) return code;
            return "en";
        }

        public static string FontName {
            get {
                string f;
                if (!Fonts.TryGetValue(lang, out f)) f = "Segoe UI";
                if (IsInstalled(f)) return f;
                return IsInstalled("Malgun Gothic") ? "Malgun Gothic" : SystemFonts.MessageBoxFont.FontFamily.Name;
            }
        }

        static bool IsInstalled(string family) {
            bool ok;
            lock (installed) {
                if (installed.TryGetValue(family, out ok)) return ok;
                try { using (new FontFamily(family)) ok = true; } catch (ArgumentException) { ok = false; }
                installed[family] = ok;
                return ok;
            }
        }
    }
}
