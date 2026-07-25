using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;


namespace ScreenGrab.Services;

public class ScreenCaptureService
{

	
	public static BitmapSource CaptureFullScreen(out System.Windows.Rect bounds)
	{
		int left = (int)SystemParameters.VirtualScreenLeft;
		int top = (int)SystemParameters.VirtualScreenTop;

			int width = (int)SystemParameters.VirtualScreenWidth;
			int height = (int)SystemParameters.VirtualScreenHeight;


			bounds = new System.Windows.Rect(left, top, width, height);

			using var bitmap = new Bitmap(width, height);

			using (var g = Graphics.FromImage(bitmap))
			{
				g.CopyFromScreen(left, top, 0, 0, new System.Drawing.Size(width, height), CopyPixelOperation.SourceCopy);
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