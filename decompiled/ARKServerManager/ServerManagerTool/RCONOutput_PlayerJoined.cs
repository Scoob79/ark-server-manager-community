using System.Windows.Media;

namespace ServerManagerTool;

public class RCONOutput_PlayerJoined : RCONOutput_TimedCommand
{
	public RCONOutput_PlayerJoined(string text)
		: base(text)
	{
		base.Foreground = new SolidColorBrush(Color.FromArgb(byte.MaxValue, 85, 142, 181));
	}
}
