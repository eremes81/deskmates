using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Win32;

namespace DeskMates {
    // Window preferences in HKCU\Software\DeskMates. The installer removes this key on uninstall.
    public sealed class Settings {
        public const string KeyPath = @"Software\DeskMates";
        public int Slots = 4, X = Int32.MinValue, Y = Int32.MinValue;
        // 0.3.7: the most desk rows the window grows to (set by dragging its top or bottom edge). Y stays the top of a
        // one-row window, so a window that grew upward opens at the same bottom edge.
        public int MaxRows = StudioWindow.DefaultMaxRows;
        // 0.3.7: sessions cleared from the list (session key -> its last update when it was cleared). A session that
        // updates again after that comes back. Entries older than a few days are dropped (Codex logs are read for 48 hours).
        public Dictionary<string, DateTime> Cleared = new Dictionary<string, DateTime>();
        const int ClearedDays = 3;
        public bool Compact, TopMost = true;
        public string Language; // 0.3.1: chosen in the installer or the right-click menu; null = follow Windows

        public static Settings Load() {
            var s = new Settings();
            try {
                using (var k = Registry.CurrentUser.OpenSubKey(KeyPath)) {
                    if (k == null) return s;
                    s.Slots = Read(k, "Slots", s.Slots);
                    s.MaxRows = Read(k, "MaxRows", s.MaxRows);
                    s.Cleared = ParseCleared(k.GetValue("Cleared") as string[]);
                    s.X = Read(k, "X", s.X); s.Y = Read(k, "Y", s.Y);
                    s.Compact = Read(k, "Compact", 0) != 0;
                    s.TopMost = Read(k, "TopMost", 1) != 0;
                    s.Language = k.GetValue("Language") as string;
                }
            } catch (Exception) { }
            return s;
        }

        public void Save() {
            try {
                using (var k = Registry.CurrentUser.CreateSubKey(KeyPath)) {
                    k.SetValue("Slots", Slots, RegistryValueKind.DWord);
                    k.SetValue("MaxRows", MaxRows, RegistryValueKind.DWord);
                    k.SetValue("Cleared", FormatCleared(Cleared, DateTime.UtcNow), RegistryValueKind.MultiString);
                    k.SetValue("X", X, RegistryValueKind.DWord); k.SetValue("Y", Y, RegistryValueKind.DWord);
                    k.SetValue("Compact", Compact ? 1 : 0, RegistryValueKind.DWord);
                    k.SetValue("TopMost", TopMost ? 1 : 0, RegistryValueKind.DWord);
                    if (!String.IsNullOrEmpty(Language)) k.SetValue("Language", Language, RegistryValueKind.String);
                }
            } catch (Exception) { }
        }

        // One line per cleared session: "<key>\t<last update, UTC ticks>".
        public static Dictionary<string, DateTime> ParseCleared(string[] lines) {
            var d = new Dictionary<string, DateTime>();
            if (lines == null) return d;
            foreach (string line in lines) {
                int tab = line == null ? -1 : line.LastIndexOf('\t'); long ticks;
                if (tab > 0 && Int64.TryParse(line.Substring(tab + 1), out ticks) && ticks >= DateTime.MinValue.Ticks && ticks <= DateTime.MaxValue.Ticks)
                    d[line.Substring(0, tab)] = new DateTime(ticks, DateTimeKind.Utc);
            }
            return d;
        }
        public static string[] FormatCleared(Dictionary<string, DateTime> cleared, DateTime now) {
            return cleared.Where(kv => (now - kv.Value).TotalDays < ClearedDays).OrderByDescending(kv => kv.Value).Take(500)
                .Select(kv => kv.Key + "\t" + kv.Value.Ticks).ToArray(); // the session's own time value, compared as it is
        }

        static int Read(RegistryKey k, string name, int fallback) {
            object v = k.GetValue(name);
            return v is int ? (int)v : fallback;
        }
    }
}
