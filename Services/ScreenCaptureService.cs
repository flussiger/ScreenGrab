using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Media.Imaging;


namespace ScreenGrab.Services;

public class ScreenCaptureService
{


	[DllImport("user32.dll")]
	private static extern int GetSystemMetrics(int nIndex);

	private const int SM_XVIRTUALSCREEN = 76;
	private const int SM_YVIRTUALSCREEN = 77;
	private const int SM_CXVIRTUALSCREEN = 78;
	private const int SM_CYVIRTUALSCREEN = 79;


	public static BitmapSource CaptureScreen(out System.Windows.Rect bounds, out double dpiScale)
	{
		int left = GetSystemMetrics(SM_XVIRTUALSCREEN);
		int top = GetSystemMetrics(SM_YVIRTUALSCREEN);
        int width = GetSystemMetrics(SM_CXVIRTUALSCREEN);
        int height = GetSystemMetrics(SM_CYVIRTUALSCREEN);

		bounds = new System.Windows.Rect(left, top, width, height);

		using var g = Graphics.FromHwnd(IntPtr.Zero);
		dpiScale = g.DpiX / 96.0;

		using var bitmap = new Bitmap(width, height);

		using (var area = Graphics.FromImage(bitmap))
		{
			area.CopyFromScreen(left, top, 0, 0, bitmap.Size);
            
		}

        return ToBitmapSource(bitmap);
    }



    private static BitmapSource ToBitmapSource(Bitmap bitmap)
	{
		using var memory = new MemoryStream();
		bitmap.Save(memory, ImageFormat.Png);
		memory.Position = 0;

		var bitmapImage = new BitmapImage();
		bitmapImage.BeginInit();
		bitmapImage.StreamSource = memory;
		bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
		bitmapImage.EndInit();
		bitmapImage.Freeze();
		return bitmapImage;
	}
}