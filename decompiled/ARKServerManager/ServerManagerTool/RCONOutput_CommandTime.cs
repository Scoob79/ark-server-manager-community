using System;
using System.Windows.Documents;

namespace ServerManagerTool;

public class RCONOutput_CommandTime : Run
{
	public RCONOutput_CommandTime()
		: this(DateTime.Now)
	{
	}

	public RCONOutput_CommandTime(DateTime time)
		: base("[" + time.ToString("g") + "] ")
	{
	}
}
