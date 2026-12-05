using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;

namespace ServerManagerTool.Common.Controls;

public class CheckBoxAndTextBlock : UserControl, IComponentConnector
{
	public static readonly DependencyProperty IsCheckedProperty = DependencyProperty.Register("IsChecked", typeof(bool), typeof(CheckBoxAndTextBlock));

	public static readonly DependencyProperty TextProperty = DependencyProperty.Register("Text", typeof(string), typeof(CheckBoxAndTextBlock));

	internal CheckBoxAndTextBlock Control;

	internal CheckBox CheckBox;

	internal TextBlock Label;

	private bool _contentLoaded;

	public bool IsChecked
	{
		get
		{
			return (bool)GetValue(IsCheckedProperty);
		}
		set
		{
			SetValue(IsCheckedProperty, value);
		}
	}

	public string Text
	{
		get
		{
			return (string)GetValue(TextProperty);
		}
		set
		{
			SetValue(TextProperty, value);
		}
	}

	public CheckBoxAndTextBlock()
	{
		InitializeComponent();
		base.Focusable = true;
		(base.Content as FrameworkElement).DataContext = this;
	}

	public new bool Focus()
	{
		return CheckBox.Focus();
	}

	private void Label_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (base.IsEnabled && CheckBox.IsEnabled)
		{
			IsChecked = !IsChecked;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("/ServerManager.Common;component/controls/checkboxandtextblock.xaml", UriKind.Relative);
			Application.LoadComponent(this, resourceLocator);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		switch (connectionId)
		{
		case 1:
			Control = (CheckBoxAndTextBlock)target;
			break;
		case 2:
			CheckBox = (CheckBox)target;
			break;
		case 3:
			Label = (TextBlock)target;
			Label.MouseLeftButtonDown += Label_MouseLeftButtonDown;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}
