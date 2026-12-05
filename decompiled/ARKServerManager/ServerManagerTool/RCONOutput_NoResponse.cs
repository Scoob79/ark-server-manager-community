using System.Windows.Media;
using WPFSharp.Globalizer;

namespace ServerManagerTool;

public class RCONOutput_NoResponse : RCONOutput_TimedCommand
{
	public RCONOutput_NoResponse()
		: base(GlobalizedApplication.Instance.GetResourceString("RCON_NoCommandResponseLabel"))
	{
		base.Foreground = Brushes.LightGray;
	}
}
