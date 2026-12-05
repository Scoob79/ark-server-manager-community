using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.Serialization;
using ServerManagerTool.Common.Model;
using ServerManagerTool.Lib.ViewModel;

namespace ServerManagerTool.Lib;

[DataContract]
public class SupplyCrateOverrideList : AggregateIniValueList<SupplyCrateOverride>
{
	public SupplyCrateOverrideList(string aggregateValueName)
		: base(aggregateValueName, (Func<IEnumerable<SupplyCrateOverride>>)null)
	{
	}

	public IEnumerable<string> RenderToView()
	{
		List<string> list = new List<string>();
		using (IEnumerator<SupplyCrateOverride> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				SupplyCrateOverride current = enumerator.Current;
				foreach (SupplyCrateItemSet itemSet in current.ItemSets)
				{
					foreach (SupplyCrateItemSetEntry itemEntry in itemSet.ItemEntries)
					{
						itemEntry.Items = new ObservableCollection<SupplyCrateItemEntrySettings>();
						for (int i = 0; i < itemEntry.ItemClassStrings.Count; i++)
						{
							float itemWeight = 0f;
							if (i < itemEntry.ItemsWeights.Count)
							{
								itemWeight = itemEntry.ItemsWeights[i];
							}
							else
							{
								list.Add("Missing Supply Crate Item Weight: Crate '" + current.SupplyCrateClassString + "'; Set '" + itemSet.SetName + "'; Entry '" + itemEntry.ItemEntryName + "'; Item '" + itemEntry.ItemClassStrings[i] + "'.");
							}
							itemEntry.Items.Add(new SupplyCrateItemEntrySettings
							{
								ItemClassString = itemEntry.ItemClassStrings[i],
								ItemWeight = itemWeight
							});
						}
					}
				}
			}
		}
		Update();
		return list;
	}

	public void RenderToModel()
	{
		using IEnumerator<SupplyCrateOverride> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			foreach (SupplyCrateItemSet itemSet in enumerator.Current.ItemSets)
			{
				foreach (SupplyCrateItemSetEntry itemEntry in itemSet.ItemEntries)
				{
					itemEntry.ItemClassStrings = new StringIniValueList(null, null);
					itemEntry.ItemsWeights = new FloatIniValueList(null, null);
					foreach (SupplyCrateItemEntrySettings item in itemEntry.Items)
					{
						itemEntry.ItemClassStrings.Add(item.ItemClassString);
						itemEntry.ItemsWeights.Add(item.ItemWeight);
					}
				}
			}
		}
	}

	public void Update(bool recursive = true)
	{
		base.IsEnabled = base.Count > 0;
		using IEnumerator<SupplyCrateOverride> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			enumerator.Current.Update(recursive);
		}
	}
}
