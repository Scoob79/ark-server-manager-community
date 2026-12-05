using System;
using System.Windows;
using ServerManagerTool.Common.Model;
using ServerManagerTool.Utils;
using WPFSharp.Globalizer;

namespace ServerManagerTool.Lib.Model;

public class ModDetail : DependencyObject
{
	private readonly GlobalizedApplication _globalizer = GlobalizedApplication.Instance;

	public static readonly DependencyProperty AppIdProperty = DependencyProperty.Register("AppId", typeof(string), typeof(ModDetail), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty IndexProperty = DependencyProperty.Register("Index", typeof(int), typeof(ModDetail), new PropertyMetadata(0));

	public static readonly DependencyProperty IsFirstProperty = DependencyProperty.Register("IsFirst", typeof(bool), typeof(ModDetail), new PropertyMetadata(false));

	public static readonly DependencyProperty IsLastProperty = DependencyProperty.Register("IsLast", typeof(bool), typeof(ModDetail), new PropertyMetadata(false));

	public static readonly DependencyProperty LastWriteTimeProperty = DependencyProperty.Register("LastWriteTime", typeof(DateTime), typeof(ModDetail), new PropertyMetadata(DateTime.MinValue));

	public static readonly DependencyProperty LastTimeUpdatedProperty = DependencyProperty.Register("LastTimeUpdated", typeof(int), typeof(ModDetail), new PropertyMetadata(0));

	public static readonly DependencyProperty ModIdProperty = DependencyProperty.Register("ModId", typeof(string), typeof(ModDetail), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty ModTypeProperty = DependencyProperty.Register("ModType", typeof(string), typeof(ModDetail), new PropertyMetadata("0"));

	public static readonly DependencyProperty ModTypeStringProperty = DependencyProperty.Register("ModTypeString", typeof(string), typeof(ModDetail), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty ModUrlProperty = DependencyProperty.Register("ModUrl", typeof(string), typeof(ModDetail), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty TimeUpdatedProperty = DependencyProperty.Register("TimeUpdated", typeof(int), typeof(ModDetail), new PropertyMetadata(0));

	public static readonly DependencyProperty TitleProperty = DependencyProperty.Register("Title", typeof(string), typeof(ModDetail), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty IsValidProperty = DependencyProperty.Register("IsValid", typeof(bool), typeof(ModDetail), new PropertyMetadata(false));

	public string AppId
	{
		get
		{
			return (string)GetValue(AppIdProperty);
		}
		set
		{
			SetValue(AppIdProperty, value);
		}
	}

	public int Index
	{
		get
		{
			return (int)GetValue(IndexProperty);
		}
		set
		{
			SetValue(IndexProperty, value);
		}
	}

	public bool IsFirst
	{
		get
		{
			return (bool)GetValue(IsFirstProperty);
		}
		set
		{
			SetValue(IsFirstProperty, value);
		}
	}

	public bool IsLast
	{
		get
		{
			return (bool)GetValue(IsLastProperty);
		}
		set
		{
			SetValue(IsLastProperty, value);
		}
	}

	public DateTime LastWriteTime
	{
		get
		{
			return (DateTime)GetValue(LastWriteTimeProperty);
		}
		set
		{
			SetValue(LastWriteTimeProperty, value);
		}
	}

	public int LastTimeUpdated
	{
		get
		{
			return (int)GetValue(LastTimeUpdatedProperty);
		}
		set
		{
			SetValue(LastTimeUpdatedProperty, value);
		}
	}

	public string ModId
	{
		get
		{
			return (string)GetValue(ModIdProperty);
		}
		set
		{
			SetValue(ModIdProperty, value);
		}
	}

	public string ModType
	{
		get
		{
			return (string)GetValue(ModTypeProperty);
		}
		set
		{
			SetValue(ModTypeProperty, value);
			SetModTypeString();
		}
	}

	public string ModTypeString
	{
		get
		{
			return (string)GetValue(ModTypeStringProperty);
		}
		set
		{
			SetValue(ModTypeStringProperty, value);
		}
	}

	public int TimeUpdated
	{
		get
		{
			return (int)GetValue(TimeUpdatedProperty);
		}
		set
		{
			SetValue(TimeUpdatedProperty, value);
		}
	}

	public string Title
	{
		get
		{
			return (string)GetValue(TitleProperty);
		}
		set
		{
			SetValue(TitleProperty, value);
			TitleFilterString = value?.ToLower();
		}
	}

	public bool IsValid
	{
		get
		{
			return (bool)GetValue(IsValidProperty);
		}
		set
		{
			SetValue(IsValidProperty, value);
		}
	}

	public bool IsOfficialMod => ModUtils.IsOfficialMod(ModId);

	public bool IsValidModType
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(ModType))
			{
				if (!ModType.Equals("2") && !ModType.Equals("4") && !ModType.Equals("1"))
				{
					return ModType.Equals("3");
				}
				return true;
			}
			return false;
		}
	}

	public string LastWriteTimeString
	{
		get
		{
			if (!(LastWriteTime == DateTime.MinValue))
			{
				return LastWriteTime.ToString();
			}
			return string.Empty;
		}
	}

	public string LastWriteTimeSortString
	{
		get
		{
			if (!(LastWriteTime == DateTime.MinValue))
			{
				return LastWriteTime.ToString("yyyyMMdd_HHmmss");
			}
			return string.Empty;
		}
	}

	public string MapName { get; set; }

	public string ModUrl => "https://steamcommunity.com/sharedfiles/filedetails/?id=" + ModId;

	public string TimeUpdatedString
	{
		get
		{
			if (TimeUpdated > 0)
			{
				return ModUtils.UnixTimeStampToDateTime(TimeUpdated).ToString();
			}
			return string.Empty;
		}
	}

	public string TimeUpdatedSortString
	{
		get
		{
			if (TimeUpdated > 0)
			{
				return ModUtils.UnixTimeStampToDateTime(TimeUpdated).ToString("yyyyMMdd_HHmmss");
			}
			return string.Empty;
		}
	}

	public string TitleFilterString { get; private set; }

	public bool UpToDate
	{
		get
		{
			if (IsValid || TimeUpdated != -1)
			{
				if (LastTimeUpdated > 0)
				{
					return LastTimeUpdated == TimeUpdated;
				}
				return false;
			}
			return true;
		}
	}

	public long FolderSize { get; set; }

	public string FolderSizeString
	{
		get
		{
			double num = Math.Pow(1024.0, 3.0);
			if ((double)FolderSize > num)
			{
				return $"{(double)FolderSize / num:N2} GB";
			}
			num = Math.Pow(1024.0, 2.0);
			if ((double)FolderSize > num)
			{
				return $"{(double)FolderSize / num:N2} MB";
			}
			num = Math.Pow(1024.0, 1.0);
			if ((double)FolderSize > num)
			{
				return $"{(double)FolderSize / num:N2} KB";
			}
			return $"{FolderSize} B";
		}
	}

	public void PopulateExtended(string modsRootFolder)
	{
		ModDetailExtended modDetailExtended = new ModDetailExtended(ModId);
		modDetailExtended.PopulateExtended(modsRootFolder);
		PopulateExtended(modDetailExtended);
	}

	public void PopulateExtended(ModDetailExtended extended)
	{
		LastTimeUpdated = extended.LastTimeUpdated;
		LastWriteTime = extended.LastWriteTime;
		MapName = extended.MapName;
		ModType = extended.ModType;
		FolderSize = extended.FolderSize;
	}

	public void SetModTypeString()
	{
		if (string.IsNullOrWhiteSpace(ModType))
		{
			ModTypeString = _globalizer.GetResourceString("ModType_Unknown");
		}
		switch (ModType)
		{
		case "2":
			ModTypeString = _globalizer.GetResourceString("ModType_Map");
			return;
		case "4":
			ModTypeString = _globalizer.GetResourceString("ModType_MapExtension");
			return;
		case "1":
			ModTypeString = _globalizer.GetResourceString("ModType_Mod");
			return;
		case "3":
			ModTypeString = _globalizer.GetResourceString("ModType_TotalConversion");
			return;
		}
		if (string.IsNullOrWhiteSpace(AppId))
		{
			ModTypeString = _globalizer.GetResourceString("ModType_Unknown");
		}
		else
		{
			ModTypeString = _globalizer.GetResourceString("ModType_NotDownloaded");
		}
	}

	public static ModDetail GetModDetail(PublishedFileDetail detail)
	{
		return new ModDetail
		{
			AppId = detail.creator_app_id,
			ModId = detail.publishedfileid,
			TimeUpdated = detail.time_updated,
			Title = detail.title,
			IsValid = true
		};
	}

	public static ModDetail GetModDetail(WorkshopFileDetail detail)
	{
		return new ModDetail
		{
			AppId = detail.creator_appid,
			ModId = detail.publishedfileid,
			TimeUpdated = detail.time_updated,
			Title = detail.title,
			IsValid = true
		};
	}

	public static ModDetail GetModDetail(WorkshopFileItem detail)
	{
		return new ModDetail
		{
			AppId = detail.AppId,
			ModId = detail.WorkshopId,
			TimeUpdated = detail.TimeUpdated,
			Title = detail.Title,
			IsValid = true
		};
	}

	public override string ToString()
	{
		return ModId + " - " + Title;
	}
}
