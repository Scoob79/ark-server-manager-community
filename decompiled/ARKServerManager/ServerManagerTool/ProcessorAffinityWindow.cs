using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Numerics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using ServerManagerTool.Common.Model;
using ServerManagerTool.Common.Utils;
using WPFSharp.Globalizer;

namespace ServerManagerTool;

public class ProcessorAffinityWindow : Window, IComponentConnector
{
	private readonly GlobalizedApplication _globalizer = GlobalizedApplication.Instance;

	public static readonly DependencyProperty ProcessorAffinityListProperty = DependencyProperty.Register("ProcessorAffinityList", typeof(ProcessorAffinityList), typeof(ProcessorAffinityWindow), new PropertyMetadata(null));

	internal CheckBox AllProcessorsCheckBox;

	internal DataGrid ModDetailsGrid;

	private bool _contentLoaded;

	public ProcessorAffinityList ProcessorAffinityList
	{
		get
		{
			return (ProcessorAffinityList)GetValue(ProcessorAffinityListProperty);
		}
		set
		{
			SetValue(ProcessorAffinityListProperty, value);
		}
	}

	public BigInteger AffinityValue { get; set; }

	public ProcessorAffinityWindow(string profileName, BigInteger affinityValue)
	{
		AffinityValue = affinityValue;
		InitializeComponent();
		WindowUtils.RemoveDefaultResourceDictionary(this, Config.Default.DefaultGlobalizationFile);
		base.Title = string.Format(_globalizer.GetResourceString("ProcessorAffinity_ProfileTitle"), profileName);
		ProcessorAffinityList = new ProcessorAffinityList(affinityValue);
		base.DataContext = this;
	}

	private void Process_Click(object sender, RoutedEventArgs e)
	{
		AffinityValue = ProcessorAffinityList.AffinityValue;
		base.DialogResult = true;
		Close();
	}

	private void SelectAll_Click(object sender, RoutedEventArgs e)
	{
		foreach (ProcessorAffinityItem processorAffinity in ProcessorAffinityList)
		{
			processorAffinity.Selected = true;
		}
	}

	private void UnselectAll_Click(object sender, RoutedEventArgs e)
	{
		foreach (ProcessorAffinityItem processorAffinity in ProcessorAffinityList)
		{
			processorAffinity.Selected = false;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("/ARK Server Manager;component/windows/processoraffinitywindow.xaml", UriKind.Relative);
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
			AllProcessorsCheckBox = (CheckBox)target;
			break;
		case 2:
			ModDetailsGrid = (DataGrid)target;
			break;
		case 3:
			((Button)target).Click += SelectAll_Click;
			break;
		case 4:
			((Button)target).Click += UnselectAll_Click;
			break;
		case 5:
			((Button)target).Click += Process_Click;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}
