using System.Windows.Media;
using WPFSharp.Globalizer;

namespace ServerManagerTool;

public class RCONOutput_ConnectionChanged : RCONOutput_TimedCommand
{
	public RCONOutput_ConnectionChanged(bool isConnected)
		: base(isConnected ? GlobalizedApplication.Instance.GetResourceString("RCON_ConnectionEstablishedLabel") : GlobalizedApplication.Instance.GetResourceString("RCON_ConnectionLostLabel"))
	{
		base.Foreground = Brushes.Orange;
	}
}
