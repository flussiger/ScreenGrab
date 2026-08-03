using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using ScreenGrab.Overlay;
using ScreenGrab.Services;
using ScreenGrab.SettingsPage;

using System;
using Microsoft.Win32;

namespace ScreenGrab
{
    public partial class MainWindow : Window
    {
        private readonly HotkeyService _hotkeyService = new();

        public MainWindow()
        {
            InitializeComponent();

            StartupManager.Register();

            var handle = new System.Windows.Interop.WindowInteropHelper(this).EnsureHandle();

            var settings = SettingsService.Load();
            var (mods, vk) = ParseHotkey(settings.Hotkey);
            _hotkeyService.Register(this, mods, vk);
            _hotkeyService.HotkeyPressed += StartCapture;

            Closed += (s, e) => _hotkeyService.Unregister();
        }

        private void Capture_Click(object sender, RoutedEventArgs e)
        {
            StartCapture();
        }

        private void StartCapture()
        {
            var screenshot = ScreenCaptureService.CaptureScreen(out var bounds, out var dpiScale);

            double left = bounds.Left / dpiScale;
            double top = bounds.Top / dpiScale;
            double width = bounds.Width / dpiScale;
            double height = bounds.Height / dpiScale;

            var selectionWindow = new SelectionWindow(screenshot, left, top, width, height, dpiScale);

            selectionWindow.RegionSelected += OnRegionSelected;
            selectionWindow.Show();
            selectionWindow.Activate();
        }

        private void OnRegionSelected(BitmapSource croppedImage)
        {
            Clipboard.SetImage(croppedImage);

            var settings = SettingsService.Load();
            var saveDir = string.IsNullOrWhiteSpace(settings.SaveLocation)
                ? Environment.GetFolderPath(Environment.SpecialFolder.Desktop)
                : settings.SaveLocation;
            var path = System.IO.Path.Combine(saveDir, $"ScreenGrab_{DateTime.Now:yyyyMMdd_HHmmss}.png");

            //string path = System.IO.Path.Combine(
            //    Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
            //    $"ScreenGrab_{DateTime.Now:yyyyMMdd_HHmmss}.png");

            using var fileStream = new System.IO.FileStream(path, System.IO.FileMode.Create);
            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(croppedImage));
            encoder.Save(fileStream);
        }

        private void About_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("ScreenGrab v1.0\nDeveloped by flussiger", "About ScreenGrab");
        }


        private void SettingsPage(object sender, RoutedEventArgs e)
        {
            var settingWindow = new SettingsWindow();
            settingWindow.HotkeySettingsChanged += (_, __) =>
            {
                try
                {
                    _hotkeyService.Unregister();
                    var settings = SettingsService.Load();
                    var (mods, vk) = ParseHotkey(settings.Hotkey);
                    _hotkeyService.Register(this, mods, vk);
                }
                catch
                {
                    // ignore
                }
            };
            settingWindow.Show();
        }

        private static (uint modifiers, uint vk) ParseHotkey(string? hotkey)
        {
            const uint MOD_ALT = 0x0001;
            const uint MOD_CONTROL = 0x0002;
            const uint MOD_SHIFT = 0x0004;
            const uint MOD_WIN = 0x0008;

            static (uint modifiers, uint vk) DefaultHotkey() =>
                (MOD_ALT, (uint)KeyInterop.VirtualKeyFromKey(Key.L));

            if (string.IsNullOrWhiteSpace(hotkey))
            {
                return DefaultHotkey();
            }

            var parts = hotkey.Split('+', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0)
            {
                return DefaultHotkey();
            }

            uint modifiers = 0;
            for (int i = 0; i < parts.Length - 1; i++)
            {
                var token = parts[i].Trim();
                if (token.Equals("Alt", StringComparison.OrdinalIgnoreCase)) modifiers |= MOD_ALT;
                else if (token.Equals("Ctrl", StringComparison.OrdinalIgnoreCase) || token.Equals("Control", StringComparison.OrdinalIgnoreCase)) modifiers |= MOD_CONTROL;
                else if (token.Equals("Shift", StringComparison.OrdinalIgnoreCase)) modifiers |= MOD_SHIFT;
                else if (token.Equals("Win", StringComparison.OrdinalIgnoreCase) || token.Equals("Windows", StringComparison.OrdinalIgnoreCase)) modifiers |= MOD_WIN;
            }

            var keyToken = parts[^1].Trim();
            if (!Enum.TryParse<Key>(keyToken, true, out var key) || key == Key.None)
            {
                return DefaultHotkey();
            }

            if (modifiers == 0)
            {
                modifiers = MOD_ALT;
            }

            return (modifiers, (uint)KeyInterop.VirtualKeyFromKey(key));
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}                   