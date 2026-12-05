using System;
using System.CodeDom.Compiler;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Navigation;
using ServerManagerTool.Common.Model;
using ServerManagerTool.Common.Utils;
using ServerManagerTool.Lib;
using ServerManagerTool.Lib.Model;
using WPFSharp.Globalizer;

namespace ServerManagerTool;

public class WorkshopFilesWindow : Window, IComponentConnector, IStyleConnector
{
	private readonly GlobalizedApplication _globalizer = GlobalizedApplication.Instance;

	private readonly ServerProfile _profile;

	private ModDetailList _modDetails;

	private readonly ModDetailsWindow _window;

	public static readonly DependencyProperty WorkshopFilesProperty = DependencyProperty.Register("WorkshopFiles", typeof(WorkshopFileList), typeof(WorkshopFilesWindow), new PropertyMetadata(null));

	public static readonly DependencyProperty WorkshopFilesViewProperty = DependencyProperty.Register("WorkshopFilesView", typeof(ICollectionView), typeof(WorkshopFilesWindow), new PropertyMetadata(null));

	public static readonly DependencyProperty WorkshopFilterStringProperty = DependencyProperty.Register("WorkshopFilterString", typeof(string), typeof(WorkshopFilesWindow), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty WorkshopFilterExistingProperty = DependencyProperty.Register("WorkshopFilterExisting", typeof(bool), typeof(WorkshopFilesWindow), new PropertyMetadata(false));

	internal TextBox WorkshopFilterStringTextBox;

	private bool _contentLoaded;

	public WorkshopFileList WorkshopFiles
	{
		get
		{
			return GetValue(WorkshopFilesProperty) as WorkshopFileList;
		}
		set
		{
			SetValue(WorkshopFilesProperty, value);
			WorkshopFilesView = CollectionViewSource.GetDefaultView(WorkshopFiles);
			WorkshopFilesView.Filter = Filter;
		}
	}

	public ICollectionView WorkshopFilesView
	{
		get
		{
			return GetValue(WorkshopFilesViewProperty) as ICollectionView;
		}
		set
		{
			SetValue(WorkshopFilesViewProperty, value);
		}
	}

	public string WorkshopFilterString
	{
		get
		{
			return (string)GetValue(WorkshopFilterStringProperty);
		}
		set
		{
			SetValue(WorkshopFilterStringProperty, value);
		}
	}

	public bool WorkshopFilterExisting
	{
		get
		{
			return (bool)GetValue(WorkshopFilterExistingProperty);
		}
		set
		{
			SetValue(WorkshopFilterExistingProperty, value);
		}
	}

	public WorkshopFilesWindow(ModDetailList modDetails, ServerProfile profile)
	{
		InitializeComponent();
		WindowUtils.RemoveDefaultResourceDictionary(this, Config.Default.DefaultGlobalizationFile);
		_profile = profile;
		base.Title = string.Format(_globalizer.GetResourceString("WorkshopFiles_ProfileTitle"), _profile?.ProfileName);
		UpdateModDetailsList(modDetails);
		base.DataContext = this;
	}

	public WorkshopFilesWindow(ModDetailsWindow window, ServerProfile profile)
	{
		InitializeComponent();
		WindowUtils.RemoveDefaultResourceDictionary(this, Config.Default.DefaultGlobalizationFile);
		_window = window;
		_profile = profile;
		base.Title = string.Format(_globalizer.GetResourceString("WorkshopFiles_ProfileTitle"), _profile?.ProfileName);
		UpdateModDetailsList(window?.ModDetails);
		base.DataContext = this;
	}

	private async void Window_Loaded(object sender, RoutedEventArgs e)
	{
		try
		{
			await LoadWorkshopItems(loadFromCacheFile: true);
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, _globalizer.GetResourceString("WorkshopFiles_Load_FailedTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void ModDetails_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		WorkshopFilesView?.Refresh();
	}

	private void Add_Click(object sender, RoutedEventArgs e)
	{
		ModDetail modDetail = ModDetail.GetModDetail((WorkshopFileItem)((Button)e.Source).DataContext);
		int num = _window?.SelectedRowIndex() ?? (-1);
		if (num >= 0)
		{
			_modDetails.Insert(num, modDetail);
		}
		else
		{
			_modDetails.Add(modDetail);
		}
	}

	private async void Reload_Click(object sender, RoutedEventArgs e)
	{
		Cursor cursor = base.Cursor;
		try
		{
			Application.Current.Dispatcher.Invoke(() => base.Cursor = Cursors.Wait);
			await Task.Delay(500);
			await LoadWorkshopItems(loadFromCacheFile: false);
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, _globalizer.GetResourceString("WorkshopFiles_Refresh_FailedTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
		}
		finally
		{
			Application.Current.Dispatcher.Invoke(() => base.Cursor = cursor);
		}
	}

	private void RequestNavigate_Click(object sender, RequestNavigateEventArgs e)
	{
		Process.Start(new ProcessStartInfo(((WorkshopFileItem)((Hyperlink)e.Source).DataContext).WorkshopUrl));
		e.Handled = true;
	}

	private async Task LoadWorkshopItems(bool loadFromCacheFile)
	{
		Cursor cursor = base.Cursor;
		try
		{
			Application.Current.Dispatcher.Invoke(() => base.Cursor = Cursors.Wait);
			await Task.Delay(500);
			WorkshopFileDetailResponse localCache = null;
			WorkshopFileDetailResponse steamCache = null;
			string appId = (_profile.SOTF_Enabled ? Config.Default.AppId_SotF : Config.Default.AppId);
			string workshopCacheFile = string.Format(Config.Default.WorkshopCacheFile, appId);
			await Task.Run(delegate
			{
				string file = Path.Combine(Config.Default.DataDir, workshopCacheFile);
				localCache = WorkshopFileDetailResponse.Load(file);
				if (loadFromCacheFile)
				{
					steamCache = localCache;
				}
				if (steamCache == null)
				{
					steamCache = SteamUtils.GetSteamModDetails(appId);
					if (steamCache != null)
					{
						steamCache.Save(file);
					}
					else
					{
						MessageBox.Show(_globalizer.GetResourceString("WorkshopFiles_Refresh_FailedLabel"), _globalizer.GetResourceString("WorkshopFiles_Refresh_FailedTitle"), MessageBoxButton.OK, MessageBoxImage.Hand);
						steamCache = localCache;
					}
				}
			});
			WorkshopFiles = WorkshopFileList.GetList(steamCache);
		}
		finally
		{
			Application.Current.Dispatcher.Invoke(() => base.Cursor = cursor);
		}
	}

	public void UpdateModDetailsList(ModDetailList modDetails)
	{
		if (_modDetails != null)
		{
			_modDetails.CollectionChanged -= ModDetails_CollectionChanged;
		}
		_modDetails = modDetails ?? new ModDetailList();
		if (_modDetails != null)
		{
			_modDetails.CollectionChanged += ModDetails_CollectionChanged;
		}
		WorkshopFilesView?.Refresh();
	}

	private void FilterWorkshopFiles_Click(object sender, RoutedEventArgs e)
	{
		WorkshopFilesView?.Refresh();
	}

	public bool Filter(object obj)
	{
		WorkshopFileItem data = obj as WorkshopFileItem;
		if (data == null)
		{
			return false;
		}
		if (WorkshopFilterExisting && _modDetails.Any((ModDetail m) => m.ModId.Equals(data.WorkshopId)))
		{
			return false;
		}
		string value = WorkshopFilterString.ToLower();
		if (string.IsNullOrWhiteSpace(value))
		{
			return true;
		}
		if (!data.WorkshopId.Contains(value))
		{
			return data.TitleFilterString.Contains(value);
		}
		return true;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("/ARK Server Manager;component/windows/workshopfileswindow.xaml", UriKind.Relative);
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
			((WorkshopFilesWindow)target).Loaded += Window_Loaded;
			break;
		case 2:
			((Button)target).Click += Reload_Click;
			break;
		case 3:
			WorkshopFilterStringTextBox = (TextBox)target;
			break;
		case 4:
			((Button)target).Click += FilterWorkshopFiles_Click;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IStyleConnector.Connect(int connectionId, object target)
	{
		switch (connectionId)
		{
		case 5:
			((Button)target).Click += Add_Click;
			break;
		case 6:
			((Hyperlink)target).RequestNavigate += RequestNavigate_Click;
			break;
		}
	}
}
