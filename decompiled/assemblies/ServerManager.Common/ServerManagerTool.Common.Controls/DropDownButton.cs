using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;

namespace ServerManagerTool.Common.Controls;

public class DropDownButton : ToggleButton
{
	public static readonly DependencyProperty MenuProperty = DependencyProperty.Register("Menu", typeof(ContextMenu), typeof(DropDownButton), new UIPropertyMetadata(null, OnMenuChanged));

	public ContextMenu Menu
	{
		get
		{
			return (ContextMenu)GetValue(MenuProperty);
		}
		set
		{
			SetValue(MenuProperty, value);
		}
	}

	public DropDownButton()
	{
		Binding binding = new Binding("Menu.IsOpen")
		{
			Source = this
		};
		SetBinding(ToggleButton.IsCheckedProperty, binding);
		base.DataContextChanged += delegate
		{
			if (Menu != null)
			{
				Menu.DataContext = base.DataContext;
			}
		};
	}

	private static void OnMenuChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		DropDownButton dropDownButton = (DropDownButton)d;
		((ContextMenu)e.NewValue).DataContext = dropDownButton.DataContext;
	}

	protected override void OnClick()
	{
		if (Menu != null)
		{
			Menu.PlacementTarget = this;
			Menu.Placement = PlacementMode.Bottom;
			Menu.IsOpen = true;
		}
	}
}
