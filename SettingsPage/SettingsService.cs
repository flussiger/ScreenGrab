using System;
using System.IO;
using System.Text.Json;

namespace ScreenGrab.SettingsPage
{
    public static class SettingsService
    {
        private static readonly string SettingsFile = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ScreenGrab", "settings.json");

        public static AppSettings Load()
        {
            try
            {
                if (!File.Exists(SettingsFile))
                {
                    var dir = Path.GetDirectoryName(SettingsFile)!;
                    if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                    var defaultSettings = new AppSettings();
                    Save(defaultSettings);
                    return defaultSettings;
                }

                var json = File.ReadAllText(SettingsFile);
                var settings = JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
                var changed = false;
                if (string.IsNullOrWhiteSpace(settings.SaveLocation))
                {
                    settings.SaveLocation = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                    changed = true;
                }
                if (string.IsNullOrWhiteSpace(settings.Hotkey))
                {
                    settings.Hotkey = "Alt+L";
                    changed = true;
                }
                if (changed)
                {
                    Save(settings);
                }
                return settings;
            }
            catch
            {
                return new AppSettings();
            }
        }

        public static void Save(AppSettings settings)
        {
            try
            {
                var dir = Path.GetDirectoryName(SettingsFile)!;
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                var json = JsonSerializer.Serialize(settings);
                File.WriteAllText(SettingsFile, json);
            }
            catch
            {
                // ignore
            }
        }
    }
}
