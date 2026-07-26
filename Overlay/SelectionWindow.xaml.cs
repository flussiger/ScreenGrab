using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace ScreenGrab.Overlay
{
    public partial class SelectionWindow : Window
    {
        private Point _startPoint;
        private bool _isSelecting;
        private readonly BitmapSource _fullScreenshot;
        private readonly double _dpiScale;

        // Fired when the user finishes selecting a region, passing the cropped bitmap
        public event Action<BitmapSource>? RegionSelected;

        public SelectionWindow(BitmapSource fullScreenshot, double left, double top, double width, double height, double dpiScale)
        {
            InitializeComponent();
            _fullScreenshot = fullScreenshot;
            _dpiScale = dpiScale;

            Left = left;
            Top = top;
            Width = width;
            Height = height;

            BackgroundImage.Source = fullScreenshot;

            OverlayCanvas.MouseLeftButtonDown += OverlayCanvas_MouseLeftButtonDown;
            OverlayCanvas.MouseMove += OverlayCanvas_MouseMove;
            OverlayCanvas.MouseLeftButtonUp += OverlayCanvas_MouseLeftButtonUp;
            KeyDown += (s, e) => { if (e.Key == Key.Escape) Close(); };
        }

        private void OverlayCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            _startPoint = e.GetPosition(OverlayCanvas);
            _isSelecting = true;
            SelectionRect.Visibility = Visibility.Visible;
            Canvas.SetLeft(SelectionRect, _startPoint.X);
            Canvas.SetTop(SelectionRect, _startPoint.Y);
            SelectionRect.Width = 0;
            SelectionRect.Height = 0;
        }

        private void OverlayCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (!_isSelecting) return;

            var current = e.GetPosition(OverlayCanvas);
            var x = Math.Min(current.X, _startPoint.X);
            var y = Math.Min(current.Y, _startPoint.Y);
            var w = Math.Abs(current.X - _startPoint.X);
            var h = Math.Abs(current.Y - _startPoint.Y);

            Canvas.SetLeft(SelectionRect, x);
            Canvas.SetTop(SelectionRect, y);
            SelectionRect.Width = w;
            SelectionRect.Height = h;
        }

        private void OverlayCanvas_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            _isSelecting = false;

            double x = Canvas.GetLeft(SelectionRect) * _dpiScale;
            double y = Canvas.GetTop(SelectionRect) * _dpiScale;
            double w = SelectionRect.Width * _dpiScale;
            double h = SelectionRect.Height * _dpiScale;

            Close();

            if (w < 2 || h < 2) return; // treat as accidental click, not a real selection

            var cropped = new CroppedBitmap(_fullScreenshot,
                new Int32Rect((int)x, (int)y, (int)w, (int)h));

            RegionSelected?.Invoke(cropped);
        }
    }
}