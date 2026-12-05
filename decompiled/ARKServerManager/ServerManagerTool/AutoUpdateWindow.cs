using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using ServerManagerTool.Common.Lib;
using ServerManagerTool.Common.Utils;
using WPFSharp.Globalizer;

namespace ServerManagerTool;

public class AutoUpdateWindow : Window, IComponentConnector
{
	private readonly GlobalizedApplication _globalizer = GlobalizedApplication.Instance;

	private readonly SteamCmdUpdater updater = new SteamCmdUpdater();

	private CancellationTokenSource cancelSource;

	internal ProgressBar CompletionProgress;

	internal Label StatusLabel;

	internal Button CancelButton;

	internal TextBlock ErrorLabel;

	private bool _contentLoaded;

	public AutoUpdateWindow()
	{
		InitializeComponent();
		WindowUtils.RemoveDefaultResourceDictionary(this, Config.Default.DefaultGlobalizationFile);
		ErrorLabel.Visibility = Visibility.Collapsed;
	}

	private void Window_Loaded(object sender, RoutedEventArgs e)
	{
		cancelSource = new CancellationTokenSource();
		updater.UpdateSteamCmdAsync(Config.Default.DataDir, new Progress<SteamCmdUpdater.Update>(async delegate(SteamCmdUpdater.Update u)
		{
			string content = (string.IsNullOrWhiteSpace(u.StatusKey) ? string.Empty : (_globalizer.GetResourceString(u.StatusKey) ?? u.StatusKey));
			StatusLabel.Content = content;
			CompletionProgress.Value = u.CompletionPercent;
			if (u.FailureText != null)
			{
				ErrorLabel.Text = u.FailureText;
				ErrorLabel.Visibility = Visibility.Visible;
				await Task.Delay(10000);
				Environment.Exit(1);
			}
			if (u.CompletionPercent >= 100f || u.Cancelled)
			{
				await Application.Current.Dispatcher.InvokeAsync(delegate
				{
					new MainWindow().Show();
					Close();
				});
			}
		}), cancelSource.Token);
	}

	private void Button_Click(object sender, RoutedEventArgs e)
	{
		if (cancelSource != null)
		{
			cancelSource.Cancel();
		}
	}

	private void Window_Closing(object sender, CancelEventArgs e)
	{
		if (cancelSource != null)
		{
			cancelSource.Cancel();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("/ARK Server Manager;component/windows/autoupdatewindow.xaml", UriKind.Relative);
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
			((AutoUpdateWindow)target).Loaded += Window_Loaded;
			((AutoUpdateWindow)target).Closing += Window_Closing;
			break;
		case 2:
			CompletionProgress = (ProgressBar)target;
			break;
		case 3:
			StatusLabel = (Label)target;
			break;
		case 4:
			CancelButton = (Button)target;
			CancelButton.Click += Button_Click;
			break;
		case 5:
			ErrorLabel = (TextBlock)target;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}
