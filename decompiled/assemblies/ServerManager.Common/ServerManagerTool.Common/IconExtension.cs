using System;
using System.Linq;
using System.Windows.Markup;
using System.Windows.Media.Imaging;

namespace ServerManagerTool.Common;

public class IconExtension : MarkupExtension
{
	private string _path;

	public string Path
	{
		get
		{
			return _path;
		}
		set
		{
			_path = "pack://application:,,," + value;
		}
	}

	public int Size { get; set; }

	public override object ProvideValue(IServiceProvider serviceProvider)
	{
		BitmapDecoder bitmapDecoder = BitmapDecoder.Create(new Uri(Path), BitmapCreateOptions.DelayCreation, BitmapCacheOption.Default);
		BitmapFrame bitmapFrame = bitmapDecoder.Frames.SingleOrDefault((BitmapFrame f) => f.Width == (double)Size);
		if (bitmapFrame == null)
		{
			bitmapFrame = bitmapDecoder.Frames.OrderBy((BitmapFrame f) => f.Width).First();
		}
		return bitmapFrame;
	}
}
