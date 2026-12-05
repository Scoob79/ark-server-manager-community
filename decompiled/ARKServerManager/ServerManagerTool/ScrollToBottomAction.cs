using System.Windows.Controls;
using System.Windows.Interactivity;

namespace ServerManagerTool;

public class ScrollToBottomAction : TriggerAction<RichTextBox>
{
	protected override void Invoke(object parameter)
	{
		base.AssociatedObject.ScrollToEnd();
	}
}
