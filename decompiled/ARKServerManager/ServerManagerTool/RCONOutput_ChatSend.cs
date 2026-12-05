namespace ServerManagerTool;

public class RCONOutput_ChatSend : RCONOutput_TimedCommand
{
	public RCONOutput_ChatSend(string target, string output)
		: base("[" + target + "] " + output)
	{
	}
}
