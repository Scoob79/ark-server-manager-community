using System;
using System.CodeDom.Compiler;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using ServerManagerTool.Common.Model;
using ServerManagerTool.Common.Utils;
using WPFSharp.Globalizer;

namespace ServerManagerTool;

public class VersionFeedWindow : Window, IComponentConnector
{
	private readonly GlobalizedApplication _globalizer = GlobalizedApplication.Instance;

	public static readonly DependencyProperty AppInstanceProperty = DependencyProperty.Register("AppInstance", typeof(App), typeof(VersionFeedWindow), new PropertyMetadata(null));

	public static readonly DependencyProperty FeedEntriesProperty = DependencyProperty.Register("FeedEntries", typeof(ObservableCollection<VersionFeedEntry>), typeof(VersionFeedWindow), new PropertyMetadata(new ObservableCollection<VersionFeedEntry>()));

	public static readonly DependencyProperty SelectedFeedEntryProperty = DependencyProperty.Register("SelectedFeedEntry", typeof(VersionFeedEntry), typeof(VersionFeedWindow), new PropertyMetadata(null));

	private string feedUri = string.Empty;

	internal ComboBox FeedEntriesComboxBox;

	private bool _contentLoaded;

	public App AppInstance
	{
		get
		{
			return GetValue(AppInstanceProperty) as App;
		}
		set
		{
			SetValue(AppInstanceProperty, value);
		}
	}

	public ObservableCollection<VersionFeedEntry> FeedEntries
	{
		get
		{
			return (ObservableCollection<VersionFeedEntry>)GetValue(FeedEntriesProperty);
		}
		set
		{
			SetValue(FeedEntriesProperty, value);
		}
	}

	public VersionFeedEntry SelectedFeedEntry
	{
		get
		{
			return (VersionFeedEntry)GetValue(SelectedFeedEntryProperty);
		}
		set
		{
			SetValue(SelectedFeedEntryProperty, value);
		}
	}

	public VersionFeedWindow(string feedUri)
	{
		AppInstance = App.Instance;
		InitializeComponent();
		WindowUtils.RemoveDefaultResourceDictionary(this, Config.Default.DefaultGlobalizationFile);
		this.feedUri = feedUri;
		base.DataContext = this;
	}

	private void Window_Loaded(object sender, RoutedEventArgs e)
	{
		try
		{
			LoadFeed();
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, _globalizer.GetResourceString("VersionFeedWindow_Load_FailedTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void PatchNotes_Click(object sender, RoutedEventArgs e)
	{
		string empty = string.Empty;
		empty = ((!AppInstance.BetaVersion) ? Config.Default.LatestASMPatchNotesUrl : Config.Default.LatestASMBetaPatchNotesUrl);
		if (!string.IsNullOrWhiteSpace(empty))
		{
			Process.Start(empty);
		}
	}

	private void LoadFeed()
	{
		FeedEntries.Clear();
		if (string.IsNullOrWhiteSpace(feedUri))
		{
			return;
		}
		VersionFeed versionFeed = VersionFeedUtils.LoadVersionFeed(feedUri, App.Instance.Version);
		if (versionFeed == null)
		{
			return;
		}
		foreach (VersionFeedEntry entry in versionFeed.Entries)
		{
			if (entry != null)
			{
				FeedEntries.Add(entry);
			}
		}
		SelectedFeedEntry = FeedEntries.OrderByDescending((VersionFeedEntry e) => e.Updated).FirstOrDefault();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("/ARK Server Manager;component/windows/versionfeedwindow.xaml", UriKind.Relative);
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
			((VersionFeedWindow)target).Loaded += Window_Loaded;
			break;
		case 2:
			FeedEntriesComboxBox = (ComboBox)target;
			break;
		case 3:
			((Button)target).Click += PatchNotes_Click;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}
