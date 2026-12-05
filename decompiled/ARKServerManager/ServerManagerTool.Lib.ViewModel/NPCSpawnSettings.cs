using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using ServerManagerTool.Enums;

namespace ServerManagerTool.Lib.ViewModel;

public class NPCSpawnSettings : DependencyObject, IEnumerable<NPCSpawnEntrySettings>, IEnumerable
{
	public Guid UniqueId = Guid.NewGuid();

	public static readonly DependencyProperty ContainerTypeProperty = DependencyProperty.Register("ContainerType", typeof(NPCSpawnContainerType), typeof(NPCSpawnSettings), new PropertyMetadata(NPCSpawnContainerType.Override));

	public static readonly DependencyProperty NPCSpawnEntriesContainerClassStringProperty = DependencyProperty.Register("NPCSpawnEntriesContainerClassString", typeof(string), typeof(NPCSpawnSettings), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty NPCSpawnEntrySettingsProperty = DependencyProperty.Register("NPCSpawnEntrySettings", typeof(ObservableCollection<NPCSpawnEntrySettings>), typeof(NPCSpawnSettings), new PropertyMetadata(null));

	public static readonly DependencyProperty ShowEntryNameColumnProperty = DependencyProperty.Register("ShowEntryNameColumn", typeof(bool), typeof(NPCSpawnSettings), new PropertyMetadata(true));

	public static readonly DependencyProperty ShowClassStringColumnProperty = DependencyProperty.Register("ShowClassStringColumn", typeof(bool), typeof(NPCSpawnSettings), new PropertyMetadata(true));

	public static readonly DependencyProperty ShowEntryWeightColumnProperty = DependencyProperty.Register("ShowEntryWeightColumn", typeof(bool), typeof(NPCSpawnSettings), new PropertyMetadata(true));

	public static readonly DependencyProperty ShowMaxPercentageColumnProperty = DependencyProperty.Register("ShowMaxPercentageColumn", typeof(bool), typeof(NPCSpawnSettings), new PropertyMetadata(true));

	public static readonly DependencyProperty ValidStatusProperty = DependencyProperty.Register("ValidStatus", typeof(string), typeof(NPCSpawnSettings), new PropertyMetadata("N"));

	public NPCSpawnContainerType ContainerType
	{
		get
		{
			return (NPCSpawnContainerType)GetValue(ContainerTypeProperty);
		}
		set
		{
			SetValue(ContainerTypeProperty, value);
			SetShowColumns();
		}
	}

	public string NPCSpawnEntriesContainerClassString
	{
		get
		{
			return (string)GetValue(NPCSpawnEntriesContainerClassStringProperty);
		}
		set
		{
			SetValue(NPCSpawnEntriesContainerClassStringProperty, value);
		}
	}

	public ObservableCollection<NPCSpawnEntrySettings> NPCSpawnEntrySettings
	{
		get
		{
			return (ObservableCollection<NPCSpawnEntrySettings>)GetValue(NPCSpawnEntrySettingsProperty);
		}
		set
		{
			SetValue(NPCSpawnEntrySettingsProperty, value);
		}
	}

	public string DisplayName => GameData.FriendlyMapSpawnerNameForClass(NPCSpawnEntriesContainerClassString);

	public bool IsValid => !string.IsNullOrWhiteSpace(NPCSpawnEntriesContainerClassString);

	public bool ShowEntryNameColumn
	{
		get
		{
			return (bool)GetValue(ShowEntryNameColumnProperty);
		}
		set
		{
			SetValue(ShowEntryNameColumnProperty, value);
		}
	}

	public bool ShowClassStringColumn
	{
		get
		{
			return (bool)GetValue(ShowClassStringColumnProperty);
		}
		set
		{
			SetValue(ShowClassStringColumnProperty, value);
		}
	}

	public bool ShowEntryWeightColumn
	{
		get
		{
			return (bool)GetValue(ShowEntryWeightColumnProperty);
		}
		set
		{
			SetValue(ShowEntryWeightColumnProperty, value);
		}
	}

	public bool ShowMaxPercentageColumn
	{
		get
		{
			return (bool)GetValue(ShowMaxPercentageColumnProperty);
		}
		set
		{
			SetValue(ShowMaxPercentageColumnProperty, value);
		}
	}

	public bool IsViewValid
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(NPCSpawnEntriesContainerClassString))
			{
				return (NPCSpawnEntrySettings?.Count ?? 0) > 0;
			}
			return false;
		}
	}

	public string ValidStatus
	{
		get
		{
			return (string)GetValue(ValidStatusProperty);
		}
		set
		{
			SetValue(ValidStatusProperty, value);
		}
	}

	public NPCSpawnSettings()
	{
		NPCSpawnEntrySettings = new ObservableCollection<NPCSpawnEntrySettings>();
	}

	private void SetShowColumns()
	{
		ShowEntryNameColumn = ContainerType != NPCSpawnContainerType.Subtract;
		ShowClassStringColumn = true;
		ShowEntryWeightColumn = ContainerType != NPCSpawnContainerType.Subtract;
		ShowMaxPercentageColumn = ContainerType != NPCSpawnContainerType.Subtract;
	}

	public IEnumerator<NPCSpawnEntrySettings> GetEnumerator()
	{
		return NPCSpawnEntrySettings.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return NPCSpawnEntrySettings.GetEnumerator();
	}

	public void Update(bool recursive = true)
	{
		if (recursive && NPCSpawnEntrySettings != null)
		{
			foreach (NPCSpawnEntrySettings nPCSpawnEntrySetting in NPCSpawnEntrySettings)
			{
				nPCSpawnEntrySetting.Update();
			}
		}
		ValidStatus = ((!IsViewValid) ? "N" : (NPCSpawnEntrySettings.Any((NPCSpawnEntrySettings i) => i.ValidStatus == "N") ? "N" : (NPCSpawnEntrySettings.Any((NPCSpawnEntrySettings i) => i.ValidStatus == "W") ? "W" : (GameData.HasMapSpawnerForClass(NPCSpawnEntriesContainerClassString) ? "Y" : "W"))));
	}
}
