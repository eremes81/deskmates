using System;
using Microsoft.Win32;

namespace DeskMates {
    // Window preferences in HKCU\Software\DeskMates. The installer removes this key on uninstall.
    public sealed class Settings {
        public const string KeyPath = @"Software\DeskMates";
        public int Slots = 4, X = Int32.MinValue, Y = Int32.MinValue;
        public bool Compact, TopMost = true;
        public string Language; // 0.3.1: chosen in the installer or the right-click menu; null = follow Windows

        public static Settings Load() {
            var s = new Settings();
            try {
                using (var k = Registry.CurrentUser.OpenSubKey(KeyPath)) {
                    if (k == null) return s;
                    s.Slots = Read(k, "Slots", s.Slots);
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
                    k.SetValue("X", X, RegistryValueKind.DWord); k.SetValue("Y", Y, RegistryValueKind.DWord);
                    k.SetValue("Compact", Compact ? 1 : 0, RegistryValueKind.DWord);
                    k.SetValue("TopMost", TopMost ? 1 : 0, RegistryValueKind.DWord);
                    if (!String.IsNullOrEmpty(Language)) k.SetValue("Language", Language, RegistryValueKind.String);
                }
            } catch (Exception) { }
        }

        static int Read(RegistryKey k, string name, int fallback) {
            object v = k.GetValue(name);
            return v is int ? (int)v : fallback;
        }
    }
}
