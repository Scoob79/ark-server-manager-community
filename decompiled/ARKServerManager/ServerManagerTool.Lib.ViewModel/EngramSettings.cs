using System.Runtime.Serialization;
using System.Windows;

namespace ServerManagerTool.Lib.ViewModel;

[DataContract]
public class EngramSettings : DependencyObject
{
	public static readonly DependencyProperty EngramClassNameProperty = DependencyProperty.Register("EngramClassName", typeof(string), typeof(EngramSettings), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty ModProperty = DependencyProperty.Register("Mod", typeof(string), typeof(EngramSettings), new PropertyMetadata("Unknown"));

	public static readonly DependencyProperty KnownEngramProperty = DependencyProperty.Register("KnownEngram", typeof(bool), typeof(EngramSettings), new PropertyMetadata(false));

	public static readonly DependencyProperty IsTekgramProperty = DependencyProperty.Register("IsTekgram", typeof(bool), typeof(EngramSettings), new PropertyMetadata(false));

	public static readonly DependencyProperty EngramLevelRequirementProperty = DependencyProperty.Register("EngramLevelRequirement", typeof(int), typeof(EngramSettings), new PropertyMetadata(0));

	public static readonly DependencyProperty EngramPointsCostProperty = DependencyProperty.Register("EngramPointsCost", typeof(int), typeof(EngramSettings), new PropertyMetadata(0));

	public static readonly DependencyProperty EngramHiddenProperty = DependencyProperty.Register("EngramHidden", typeof(bool), typeof(EngramSettings), new PropertyMetadata(false));

	public static readonly DependencyProperty RemoveEngramPreReqProperty = DependencyProperty.Register("RemoveEngramPreReq", typeof(bool), typeof(EngramSettings), new PropertyMetadata(false));

	public static readonly DependencyProperty EngramAutoUnlockProperty = DependencyProperty.Register("EngramAutoUnlock", typeof(bool), typeof(EngramSettings), new PropertyMetadata(false));

	public static readonly DependencyProperty LevelToAutoUnlockProperty = DependencyProperty.Register("LevelToAutoUnlock", typeof(int), typeof(EngramSettings), new PropertyMetadata(0));

	public static readonly DependencyProperty SaveEngramOverrideProperty = DependencyProperty.Register("SaveEngramOverride", typeof(bool), typeof(EngramSettings), new PropertyMetadata(false));

	[DataMember]
	public string EngramClassName
	{
		get
		{
			return (string)GetValue(EngramClassNameProperty);
		}
		set
		{
			SetValue(EngramClassNameProperty, value);
		}
	}

	[DataMember]
	public string Mod
	{
		get
		{
			return (string)GetValue(ModProperty);
		}
		set
		{
			SetValue(ModProperty, value);
		}
	}

	public bool KnownEngram
	{
		get
		{
			return (bool)GetValue(KnownEngramProperty);
		}
		set
		{
			SetValue(KnownEngramProperty, value);
		}
	}

	[DataMember]
	public bool IsTekgram
	{
		get
		{
			return (bool)GetValue(IsTekgramProperty);
		}
		set
		{
			SetValue(IsTekgramProperty, value);
		}
	}

	public bool IsValid => !string.IsNullOrWhiteSpace(EngramClassName);

	[DataMember]
	public int EngramLevelRequirement
	{
		get
		{
			return (int)GetValue(EngramLevelRequirementProperty);
		}
		set
		{
			SetValue(EngramLevelRequirementProperty, value);
		}
	}

	[DataMember]
	public int EngramPointsCost
	{
		get
		{
			return (int)GetValue(EngramPointsCostProperty);
		}
		set
		{
			SetValue(EngramPointsCostProperty, value);
		}
	}

	[DataMember]
	public bool EngramHidden
	{
		get
		{
			return (bool)GetValue(EngramHiddenProperty);
		}
		set
		{
			SetValue(EngramHiddenProperty, value);
		}
	}

	[DataMember]
	public bool RemoveEngramPreReq
	{
		get
		{
			return (bool)GetValue(RemoveEngramPreReqProperty);
		}
		set
		{
			SetValue(RemoveEngramPreReqProperty, value);
		}
	}

	[DataMember]
	public bool EngramAutoUnlock
	{
		get
		{
			return (bool)GetValue(EngramAutoUnlockProperty);
		}
		set
		{
			SetValue(EngramAutoUnlockProperty, value);
		}
	}

	[DataMember]
	public int LevelToAutoUnlock
	{
		get
		{
			return (int)GetValue(LevelToAutoUnlockProperty);
		}
		set
		{
			SetValue(LevelToAutoUnlockProperty, value);
		}
	}

	[DataMember]
	public bool SaveEngramOverride
	{
		get
		{
			return (bool)GetValue(SaveEngramOverrideProperty);
		}
		set
		{
			SetValue(SaveEngramOverrideProperty, value);
		}
	}

	public string DisplayName => GameData.FriendlyEngramNameForClass(EngramClassName);

	public string DisplayMod => GameData.FriendlyNameForClass("Mod_" + Mod, returnNullIfNotFound: true) ?? Mod;

	public string SaveEngramOverrideSort => $"{SaveEngramOverride}|{IsTekgram}|{DisplayName}|{Mod}";

	public string NameSort => DisplayName + "|" + Mod;

	public string ModSort => $"{Mod}|{IsTekgram}|{DisplayName}";

	public string IsTekgramSort => $"{IsTekgram}|{DisplayName}|{Mod}";

	public string EngramLevelRequirementSort => $"{EngramLevelRequirement:0000000000}|{IsTekgram}|{DisplayName}|{Mod}";

	public string EngramPointsCostSort => $"{EngramPointsCost:0000000000}|{IsTekgram}|{DisplayName}|{Mod}";

	public string EngramHiddenSort => $"{EngramHidden}|{IsTekgram}|{DisplayName}|{Mod}";

	public string RemoveEngramPreReqSort => $"{RemoveEngramPreReq}|{IsTekgram}|{DisplayName}|{Mod}";

	public string EngramAutoUnlockSort => $"{EngramAutoUnlock}|{IsTekgram}|{DisplayName}|{Mod}";

	public string LevelToAutoUnlockSort => $"{LevelToAutoUnlock:0000000000}|{IsTekgram}|{DisplayName}|{Mod}";

	public bool ShouldSaveEngramEntry(bool onlyAllowSpecifiedEngrams)
	{
		if (onlyAllowSpecifiedEngrams)
		{
			return SaveEngramOverride;
		}
		Engram engram = GameData.GetEngramForClass(EngramClassName);
		if (engram == null)
		{
			engram = new Engram();
		}
		int num = ((!IsTekgram) ? EngramLevelRequirement : 0);
		int num2 = ((!IsTekgram) ? EngramPointsCost : 0);
		bool engramHidden = EngramHidden;
		bool removeEngramPreReq = RemoveEngramPreReq;
		return !num.Equals(engram.EngramLevelRequirement) || !num2.Equals(engram.EngramPointsCost) || engramHidden || removeEngramPreReq;
	}

	public bool ShouldSaveEngramAutoUnlock(bool onlyAllowSpecifiedEngrams)
	{
		if (onlyAllowSpecifiedEngrams && !SaveEngramOverride)
		{
			return false;
		}
		return EngramAutoUnlock;
	}

	public EngramEntry GetEngramEntry()
	{
		EngramEntry engramEntry = new EngramEntry
		{
			EngramClassName = EngramClassName,
			EngramLevelRequirement = EngramLevelRequirement,
			EngramPointsCost = EngramPointsCost,
			EngramHidden = EngramHidden,
			RemoveEngramPreReq = RemoveEngramPreReq
		};
		if (IsTekgram)
		{
			engramEntry.EngramLevelRequirement = 0;
			engramEntry.EngramPointsCost = 0;
		}
		return engramEntry;
	}

	public EngramAutoUnlock GetEngramAutoUnlock()
	{
		return new EngramAutoUnlock
		{
			EngramClassName = EngramClassName,
			LevelToAutoUnlock = LevelToAutoUnlock
		};
	}
}
