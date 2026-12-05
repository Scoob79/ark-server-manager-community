using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace ServerManagerTool.Common.Controls;

public class AnnotatedIntSlider : UserControl, IComponentConnector
{
	public static readonly DependencyProperty LabelProperty = DependencyProperty.Register("Label", typeof(string), typeof(AnnotatedIntSlider));

	public static readonly DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(int), typeof(AnnotatedIntSlider), new FrameworkPropertyMetadata(0, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

	public static readonly DependencyProperty SuffixProperty = DependencyProperty.Register("Suffix", typeof(string), typeof(AnnotatedIntSlider));

	public static readonly DependencyProperty MinimumProperty = DependencyProperty.Register("Minimum", typeof(int), typeof(AnnotatedIntSlider));

	public static readonly DependencyProperty MaximumProperty = DependencyProperty.Register("Maximum", typeof(int), typeof(AnnotatedIntSlider));

	public static readonly DependencyProperty LargeChangeProperty = DependencyProperty.Register("LargeChange", typeof(int), typeof(AnnotatedIntSlider));

	public static readonly DependencyProperty SmallChangeProperty = DependencyProperty.Register("SmallChange", typeof(int), typeof(AnnotatedIntSlider));

	public static readonly DependencyProperty TickFrequencyProperty = DependencyProperty.Register("TickFrequency", typeof(int), typeof(AnnotatedIntSlider));

	public static readonly DependencyProperty LabelRelativeWidthProperty = DependencyProperty.Register("LabelRelativeWidth", typeof(string), typeof(AnnotatedIntSlider), new PropertyMetadata("4*"));

	public static readonly DependencyProperty LabelRelativeMinWidthProperty = DependencyProperty.Register("LabelRelativeMinWidth", typeof(string), typeof(AnnotatedIntSlider), new PropertyMetadata("0"));

	public static readonly DependencyProperty SliderRelativeWidthProperty = DependencyProperty.Register("SliderRelativeWidth", typeof(string), typeof(AnnotatedIntSlider), new PropertyMetadata("8*"));

	public static readonly DependencyProperty SliderRelativeMinWidthProperty = DependencyProperty.Register("SliderRelativeMinWidth", typeof(string), typeof(AnnotatedIntSlider), new PropertyMetadata("0"));

	public static readonly DependencyProperty ValueRelativeWidthProperty = DependencyProperty.Register("ValueRelativeWidth", typeof(string), typeof(AnnotatedIntSlider), new PropertyMetadata("2*"));

	public static readonly DependencyProperty ValueRelativeMinWidthProperty = DependencyProperty.Register("ValueRelativeMinWidth", typeof(string), typeof(AnnotatedIntSlider), new PropertyMetadata("50"));

	public static readonly DependencyProperty ValueRelativeMinHeightProperty = DependencyProperty.Register("ValueRelativeMinHeight", typeof(string), typeof(AnnotatedIntSlider), new PropertyMetadata("25"));

	public static readonly DependencyProperty SuffixRelativeWidthProperty = DependencyProperty.Register("SuffixRelativeWidth", typeof(string), typeof(AnnotatedIntSlider), new PropertyMetadata("1*"));

	public static readonly DependencyProperty SuffixRelativeMinWidthProperty = DependencyProperty.Register("SuffixRelativeMinWidth", typeof(string), typeof(AnnotatedIntSlider), new PropertyMetadata("0"));

	internal AnnotatedIntSlider Control;

	internal Slider Slider;

	internal TextBox Text;

	private bool _contentLoaded;

	public string Label
	{
		get
		{
			return (string)GetValue(LabelProperty);
		}
		set
		{
			SetValue(LabelProperty, value);
		}
	}

	public int Value
	{
		get
		{
			return (int)GetValue(ValueProperty);
		}
		set
		{
			SetValue(ValueProperty, value);
		}
	}

	public string Suffix
	{
		get
		{
			return (string)GetValue(SuffixProperty);
		}
		set
		{
			SetValue(SuffixProperty, value);
		}
	}

	public int Minimum
	{
		get
		{
			return (int)GetValue(MinimumProperty);
		}
		set
		{
			SetValue(MinimumProperty, value);
		}
	}

	public int Maximum
	{
		get
		{
			return (int)GetValue(MaximumProperty);
		}
		set
		{
			SetValue(MaximumProperty, value);
		}
	}

	public int LargeChange
	{
		get
		{
			return (int)GetValue(LargeChangeProperty);
		}
		set
		{
			SetValue(LargeChangeProperty, value);
		}
	}

	public int SmallChange
	{
		get
		{
			return (int)GetValue(SmallChangeProperty);
		}
		set
		{
			SetValue(SmallChangeProperty, value);
		}
	}

	public int TickFrequency
	{
		get
		{
			return (int)GetValue(TickFrequencyProperty);
		}
		set
		{
			SetValue(TickFrequencyProperty, value);
		}
	}

	public string LabelRelativeWidth
	{
		get
		{
			return (string)GetValue(LabelRelativeWidthProperty);
		}
		set
		{
			SetValue(LabelRelativeWidthProperty, value);
		}
	}

	public string LabelRelativeMinWidth
	{
		get
		{
			return (string)GetValue(LabelRelativeMinWidthProperty);
		}
		set
		{
			SetValue(LabelRelativeMinWidthProperty, value);
		}
	}

	public string SliderRelativeWidth
	{
		get
		{
			return (string)GetValue(SliderRelativeWidthProperty);
		}
		set
		{
			SetValue(SliderRelativeWidthProperty, value);
		}
	}

	public string SliderRelativeMinWidth
	{
		get
		{
			return (string)GetValue(SliderRelativeMinWidthProperty);
		}
		set
		{
			SetValue(SliderRelativeMinWidthProperty, value);
		}
	}

	public string ValueRelativeWidth
	{
		get
		{
			return (string)GetValue(ValueRelativeWidthProperty);
		}
		set
		{
			SetValue(ValueRelativeWidthProperty, value);
		}
	}

	public string ValueRelativeMinWidth
	{
		get
		{
			return (string)GetValue(ValueRelativeMinWidthProperty);
		}
		set
		{
			SetValue(ValueRelativeMinWidthProperty, value);
		}
	}

	public string ValueRelativeMinHeight
	{
		get
		{
			return (string)GetValue(ValueRelativeMinHeightProperty);
		}
		set
		{
			SetValue(ValueRelativeMinHeightProperty, value);
		}
	}

	public string SuffixRelativeWidth
	{
		get
		{
			return (string)GetValue(SuffixRelativeWidthProperty);
		}
		set
		{
			SetValue(SuffixRelativeWidthProperty, value);
		}
	}

	public string SuffixRelativeMinWidth
	{
		get
		{
			return (string)GetValue(SuffixRelativeMinWidthProperty);
		}
		set
		{
			SetValue(SuffixRelativeMinWidthProperty, value);
		}
	}

	public AnnotatedIntSlider()
	{
		InitializeComponent();
		base.Focusable = true;
		(base.Content as FrameworkElement).DataContext = this;
	}

	private void Slider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
	{
		if (Slider.IsFocused)
		{
			Value = (int)e.NewValue;
		}
	}

	public new bool Focus()
	{
		return Slider.Focus();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("/ServerManager.Common;component/controls/annotatedintslider.xaml", UriKind.Relative);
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
			Control = (AnnotatedIntSlider)target;
			break;
		case 2:
			Slider = (Slider)target;
			Slider.ValueChanged += Slider_ValueChanged;
			break;
		case 3:
			Text = (TextBox)target;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}
