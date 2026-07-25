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
using System;

namespace ScreenGrab
{
    public partial class MainWindow : Window
    {

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Capture_Click(object sender, RoutedEventArgs e)
        {
            StartCapture();
        }

        private void StartCapture()
        {
            var screenshot = ScreenCaptureService.CaptureFullScreen(out var bounds);

            var selectionWindow = new SelectionWindow(screenshot, bounds.Left, bounds.Top, bounds.Width, bounds.Height);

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

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}