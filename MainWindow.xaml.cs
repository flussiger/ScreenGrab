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

            _hotkeyService.Register(this, 1, 0x53);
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

            string path = System.IO.Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                $"ScreenGrab_{DateTime.Now:yyyyMMdd_HHmmss}.png");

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
            settingWindow.Show();
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}