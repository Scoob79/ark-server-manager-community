using System.Windows.Documents;
using System.Windows.Media;

namespace ServerManagerTool;

public class RCONOutput_Comment : Run
{
	public RCONOutput_Comment(string value)
		: base(value)
	{
		base.Foreground = Brushes.Green;
	}
}
