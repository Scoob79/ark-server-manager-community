using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using ServerManagerTool.Common.Model;

namespace ServerManagerTool.Lib.ViewModel;

[DataContract]
public class EngramSettingsList : SortableObservableCollection<EngramSettings>, INotifyPropertyChanged
{
	private Dictionary<string, object> _properties = new Dictionary<string, object>();

	public bool IsEnabled
	{
		get
		{
			return Get<bool>("IsEnabled");
		}
		set
		{
			Set(value, "IsEnabled");
		}
	}

	[DataMember]
	public bool OnlyAllowSpecifiedEngrams
	{
		get
		{
			return Get<bool>("OnlyAllowSpecifiedEngrams");
		}
		set
		{
			Set(value, "OnlyAllowSpecifiedEngrams");
		}
	}

	public EngramEntryList OverrideNamedEngramEntries { get; }

	public EngramAutoUnlockList EngramEntryAutoUnlocks { get; }

	internal EngramSettingsList()
	{
		Reset();
	}

	public EngramSettingsList(EngramEntryList overrideNamedEngramEntries, EngramAutoUnlockList engramEntryAutoUnlocks)
	{
		OverrideNamedEngramEntries = overrideNamedEngramEntries;
		EngramEntryAutoUnlocks = engramEntryAutoUnlocks;
		Reset();
	}

	public EngramSettings CreateEngramSetting(string className, string mod, bool knownEngram, bool isTekgram)
	{
		return new EngramSettings
		{
			EngramClassName = className,
			Mod = mod,
			KnownEngram = knownEngram,
			IsTekgram = isTekgram
		};
	}

	public void Reset()
	{
		Clear();
		IsEnabled = false;
		foreach (Engram engram in GameData.GetEngrams())
		{
			EngramSettings engramSettings = CreateEngramSetting(engram.EngramClassName, engram.Mod, engram.KnownEngram, engram.IsTekgram);
			engramSettings.EngramLevelRequirement = engram.EngramLevelRequirement;
			engramSettings.EngramPointsCost = engram.EngramPointsCost;
			engramSettings.LevelToAutoUnlock = engram.EngramLevelRequirement;
			Add(engramSettings);
		}
	}

	public void RenderToView()
	{
		Reset();
		if (OverrideNamedEngramEntries != null)
		{
			foreach (EngramEntry entry in OverrideNamedEngramEntries)
			{
				if (string.IsNullOrWhiteSpace(entry.EngramClassName))
				{
					continue;
				}
				if (!this.Any((EngramSettings vi) => vi.EngramClassName == entry.EngramClassName))
				{
					Engram engramForClass = GameData.GetEngramForClass(entry.EngramClassName);
					Add(CreateEngramSetting(entry.EngramClassName, engramForClass?.Mod ?? "Unknown", engramForClass?.KnownEngram ?? false, engramForClass?.IsTekgram ?? false));
				}
				foreach (EngramSettings item in this.Where((EngramSettings vi) => vi.EngramClassName == entry.EngramClassName))
				{
					item.EngramLevelRequirement = entry.EngramLevelRequirement;
					item.EngramPointsCost = entry.EngramPointsCost;
					item.EngramHidden = entry.EngramHidden;
					item.RemoveEngramPreReq = entry.RemoveEngramPreReq;
					item.LevelToAutoUnlock = entry.EngramLevelRequirement;
					item.SaveEngramOverride = true;
					if (item.IsTekgram)
					{
						item.EngramLevelRequirement = 0;
						item.EngramPointsCost = 0;
						item.LevelToAutoUnlock = 0;
					}
					IsEnabled = true;
				}
			}
		}
		if (EngramEntryAutoUnlocks == null)
		{
			return;
		}
		foreach (EngramAutoUnlock entry2 in EngramEntryAutoUnlocks)
		{
			if (string.IsNullOrWhiteSpace(entry2.EngramClassName))
			{
				continue;
			}
			if (!this.Any((EngramSettings vi) => vi.EngramClassName == entry2.EngramClassName))
			{
				Engram engramForClass2 = GameData.GetEngramForClass(entry2.EngramClassName);
				Add(CreateEngramSetting(entry2.EngramClassName, engramForClass2?.Mod ?? "Unknown", engramForClass2?.KnownEngram ?? false, engramForClass2?.IsTekgram ?? false));
			}
			foreach (EngramSettings item2 in this.Where((EngramSettings vi) => vi.EngramClassName == entry2.EngramClassName))
			{
				item2.EngramAutoUnlock = true;
				item2.LevelToAutoUnlock = entry2.LevelToAutoUnlock;
				item2.SaveEngramOverride = true;
				IsEnabled = true;
			}
		}
	}

	public void RenderToModel()
	{
		if (OverrideNamedEngramEntries != null)
		{
			OverrideNamedEngramEntries.Clear();
			OverrideNamedEngramEntries.IsEnabled = false;
		}
		if (EngramEntryAutoUnlocks != null)
		{
			EngramEntryAutoUnlocks.Clear();
			EngramEntryAutoUnlocks.IsEnabled = false;
		}
		if (!IsEnabled)
		{
			return;
		}
		using IEnumerator<EngramSettings> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			EngramSettings current = enumerator.Current;
			if (current.IsValid && !string.IsNullOrWhiteSpace(current.EngramClassName))
			{
				if (OverrideNamedEngramEntries != null && current.ShouldSaveEngramEntry(OnlyAllowSpecifiedEngrams))
				{
					OverrideNamedEngramEntries.Add(current.GetEngramEntry());
					OverrideNamedEngramEntries.IsEnabled = true;
				}
				if (EngramEntryAutoUnlocks != null && current.ShouldSaveEngramAutoUnlock(OnlyAllowSpecifiedEngrams))
				{
					EngramEntryAutoUnlocks.Add(current.GetEngramAutoUnlock());
					EngramEntryAutoUnlocks.IsEnabled = true;
				}
			}
		}
	}

	protected T Get<T>([CallerMemberName] string name = null)
	{
		object value = null;
		Dictionary<string, object> properties = _properties;
		if (properties != null && properties.TryGetValue(name, out value))
		{
			if (value != null)
			{
				return (T)value;
			}
			return default(T);
		}
		return default(T);
	}

	protected void Set<T>(T value, [CallerMemberName] string name = null)
	{
		if (!object.Equals(value, Get<T>(name)))
		{
			if (_properties == null)
			{
				_properties = new Dictionary<string, object>();
			}
			_properties[name] = value;
			OnPropertyChanged(new PropertyChangedEventArgs(name));
		}
	}
}
