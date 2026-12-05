using System.Windows.Documents;

namespace ServerManagerTool;

public class RCONOutput_TimedCommand : Span
{
	protected RCONOutput_TimedCommand()
	{
		base.Inlines.Add(new RCONOutput_CommandTime());
	}

	public RCONOutput_TimedCommand(Inline output)
		: this()
	{
		base.Inlines.Add(output);
	}

	public RCONOutput_TimedCommand(string output)
		: this(new Run(output))
	{
	}
}
