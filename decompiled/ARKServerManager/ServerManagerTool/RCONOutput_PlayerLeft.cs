using System.Windows.Media;

namespace ServerManagerTool;

public class RCONOutput_PlayerLeft : RCONOutput_TimedCommand
{
	public RCONOutput_PlayerLeft(string text)
		: base(text)
	{
		base.Foreground = new SolidColorBrush(Color.FromArgb(byte.MaxValue, 62, 104, 132));
	}
}
