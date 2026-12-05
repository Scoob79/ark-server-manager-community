using System.Windows.Media;

namespace ServerManagerTool;

public class RCONOutput_Broadcast : RCONOutput_ChatSend
{
	public RCONOutput_Broadcast(string output)
		: base("ALL", output)
	{
		base.Foreground = Brushes.Orange;
	}
}
