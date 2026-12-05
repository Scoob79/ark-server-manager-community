using System.Collections.Generic;
using System.Linq;
using ServerManagerTool.Common.Model;
using ServerManagerTool.Enums;

namespace ServerManagerTool.Lib.ViewModel;

public class NPCSpawnSettingsList : SortableObservableCollection<NPCSpawnSettings>
{
	public NPCSpawnContainerList<NPCSpawnContainer> ConfigAddNPCSpawnEntriesContainer { get; }

	public NPCSpawnContainerList<NPCSpawnContainer> ConfigSubtractNPCSpawnEntriesContainer { get; }

	public NPCSpawnContainerList<NPCSpawnContainer> ConfigOverrideNPCSpawnEntriesContainer { get; }

	public NPCSpawnSettingsList()
	{
		Reset();
	}

	public NPCSpawnSettingsList(NPCSpawnContainerList<NPCSpawnContainer> configAddNPCSpawnEntriesContainer, NPCSpawnContainerList<NPCSpawnContainer> configSubtractNPCSpawnEntriesContainer, NPCSpawnContainerList<NPCSpawnContainer> configOverrideNPCSpawnEntriesContainer)
	{
		ConfigAddNPCSpawnEntriesContainer = configAddNPCSpawnEntriesContainer;
		ConfigSubtractNPCSpawnEntriesContainer = configSubtractNPCSpawnEntriesContainer;
		ConfigOverrideNPCSpawnEntriesContainer = configOverrideNPCSpawnEntriesContainer;
		Reset();
	}

	public void Reset()
	{
		Clear();
	}

	public void RenderToView()
	{
		Reset();
		foreach (NPCSpawnContainer item4 in ConfigAddNPCSpawnEntriesContainer)
		{
			if (!item4.IsValid)
			{
				continue;
			}
			NPCSpawnSettings nPCSpawnSettings = new NPCSpawnSettings
			{
				UniqueId = item4.UniqueId,
				ContainerType = NPCSpawnContainerType.Add,
				NPCSpawnEntriesContainerClassString = item4.NPCSpawnEntriesContainerClassString
			};
			foreach (NPCSpawnEntry nPCSpawnEntry in item4.NPCSpawnEntries)
			{
				nPCSpawnSettings.NPCSpawnEntrySettings.Add(new NPCSpawnEntrySettings
				{
					AnEntryName = nPCSpawnEntry.AnEntryName,
					NPCClassString = nPCSpawnEntry.NPCsToSpawnStrings,
					EntryWeight = nPCSpawnEntry.EntryWeight
				});
			}
			foreach (NPCSpawnLimit item in item4.NPCSpawnLimits)
			{
				NPCSpawnEntrySettings nPCSpawnEntrySettings = nPCSpawnSettings.NPCSpawnEntrySettings.FirstOrDefault((NPCSpawnEntrySettings i) => i.NPCClassString.Equals(item.NPCClassString));
				if (nPCSpawnEntrySettings != null)
				{
					nPCSpawnEntrySettings.MaxPercentageOfDesiredNumToAllow = item.MaxPercentageOfDesiredNumToAllow;
				}
			}
			Add(nPCSpawnSettings);
		}
		foreach (NPCSpawnContainer item5 in ConfigSubtractNPCSpawnEntriesContainer)
		{
			if (!item5.IsValid)
			{
				continue;
			}
			NPCSpawnSettings nPCSpawnSettings2 = new NPCSpawnSettings
			{
				UniqueId = item5.UniqueId,
				ContainerType = NPCSpawnContainerType.Subtract,
				NPCSpawnEntriesContainerClassString = item5.NPCSpawnEntriesContainerClassString
			};
			foreach (NPCSpawnEntry nPCSpawnEntry2 in item5.NPCSpawnEntries)
			{
				nPCSpawnSettings2.NPCSpawnEntrySettings.Add(new NPCSpawnEntrySettings
				{
					AnEntryName = nPCSpawnEntry2.AnEntryName,
					NPCClassString = nPCSpawnEntry2.NPCsToSpawnStrings,
					EntryWeight = nPCSpawnEntry2.EntryWeight
				});
			}
			foreach (NPCSpawnLimit item2 in item5.NPCSpawnLimits)
			{
				NPCSpawnEntrySettings nPCSpawnEntrySettings2 = nPCSpawnSettings2.NPCSpawnEntrySettings.FirstOrDefault((NPCSpawnEntrySettings i) => i.NPCClassString.Equals(item2.NPCClassString));
				if (nPCSpawnEntrySettings2 != null)
				{
					nPCSpawnEntrySettings2.MaxPercentageOfDesiredNumToAllow = item2.MaxPercentageOfDesiredNumToAllow;
				}
			}
			Add(nPCSpawnSettings2);
		}
		foreach (NPCSpawnContainer item6 in ConfigOverrideNPCSpawnEntriesContainer)
		{
			if (!item6.IsValid)
			{
				continue;
			}
			NPCSpawnSettings nPCSpawnSettings3 = new NPCSpawnSettings
			{
				UniqueId = item6.UniqueId,
				ContainerType = NPCSpawnContainerType.Override,
				NPCSpawnEntriesContainerClassString = item6.NPCSpawnEntriesContainerClassString
			};
			foreach (NPCSpawnEntry nPCSpawnEntry3 in item6.NPCSpawnEntries)
			{
				nPCSpawnSettings3.NPCSpawnEntrySettings.Add(new NPCSpawnEntrySettings
				{
					AnEntryName = nPCSpawnEntry3.AnEntryName,
					NPCClassString = nPCSpawnEntry3.NPCsToSpawnStrings,
					EntryWeight = nPCSpawnEntry3.EntryWeight
				});
			}
			foreach (NPCSpawnLimit item3 in item6.NPCSpawnLimits)
			{
				NPCSpawnEntrySettings nPCSpawnEntrySettings3 = nPCSpawnSettings3.NPCSpawnEntrySettings.FirstOrDefault((NPCSpawnEntrySettings i) => i.NPCClassString.Equals(item3.NPCClassString));
				if (nPCSpawnEntrySettings3 != null)
				{
					nPCSpawnEntrySettings3.MaxPercentageOfDesiredNumToAllow = item3.MaxPercentageOfDesiredNumToAllow;
				}
			}
			Add(nPCSpawnSettings3);
		}
		Update();
	}

	public void RenderToModel()
	{
		ConfigAddNPCSpawnEntriesContainer.Clear();
		ConfigSubtractNPCSpawnEntriesContainer.Clear();
		ConfigOverrideNPCSpawnEntriesContainer.Clear();
		ConfigAddNPCSpawnEntriesContainer.IsEnabled = false;
		ConfigSubtractNPCSpawnEntriesContainer.IsEnabled = false;
		ConfigOverrideNPCSpawnEntriesContainer.IsEnabled = false;
		using IEnumerator<NPCSpawnSettings> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			NPCSpawnSettings current = enumerator.Current;
			if (current.IsValid)
			{
				NPCSpawnContainer nPCSpawnContainer = new NPCSpawnContainer
				{
					UniqueId = current.UniqueId,
					NPCSpawnEntriesContainerClassString = current.NPCSpawnEntriesContainerClassString
				};
				nPCSpawnContainer.NPCSpawnEntries.AddRange(from s in current.NPCSpawnEntrySettings
					where s.IsValid
					select new NPCSpawnEntry
					{
						AnEntryName = (string.IsNullOrWhiteSpace(s.AnEntryName) ? string.Empty : s.AnEntryName),
						EntryWeight = s.EntryWeight,
						NPCsToSpawnStrings = s.NPCClassString
					});
				nPCSpawnContainer.NPCSpawnLimits.AddRange(from s in current.NPCSpawnEntrySettings
					where s.IsValid
					select new NPCSpawnLimit
					{
						NPCClassString = s.NPCClassString,
						MaxPercentageOfDesiredNumToAllow = s.MaxPercentageOfDesiredNumToAllow
					});
				switch (current.ContainerType)
				{
				case NPCSpawnContainerType.Add:
					ConfigAddNPCSpawnEntriesContainer.Add(nPCSpawnContainer);
					ConfigAddNPCSpawnEntriesContainer.IsEnabled = true;
					break;
				case NPCSpawnContainerType.Subtract:
					ConfigSubtractNPCSpawnEntriesContainer.Add(nPCSpawnContainer);
					ConfigSubtractNPCSpawnEntriesContainer.IsEnabled = true;
					break;
				case NPCSpawnContainerType.Override:
					ConfigOverrideNPCSpawnEntriesContainer.Add(nPCSpawnContainer);
					ConfigOverrideNPCSpawnEntriesContainer.IsEnabled = true;
					break;
				}
			}
		}
	}

	public void Update(bool recursive = true)
	{
		using IEnumerator<NPCSpawnSettings> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			enumerator.Current.Update(recursive);
		}
	}
}
