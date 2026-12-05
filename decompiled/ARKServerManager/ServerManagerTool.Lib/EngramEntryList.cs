using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using ServerManagerTool.Common.Model;

namespace ServerManagerTool.Lib;

[DataContract]
public class EngramEntryList : AggregateIniValueList<EngramEntry>
{
	public EngramEntryList(string aggregateValueName)
		: base(aggregateValueName, (Func<IEnumerable<EngramEntry>>)null)
	{
	}

	public override void FromIniValues(IEnumerable<string> iniValues)
	{
		IEnumerable<EngramEntry> source = iniValues?.Select(AggregateIniValue.FromINIValue<EngramEntry>);
		Clear();
		AddRange(source.Where((EngramEntry i) => !this.Any((EngramEntry e) => e.IsEquivalent(i))));
		foreach (EngramEntry item in source.Where((EngramEntry i) => this.Any((EngramEntry e) => e.IsEquivalent(i))))
		{
			EngramEntry engramEntry = this.FirstOrDefault((EngramEntry r) => r.IsEquivalent(item));
			engramEntry.EngramLevelRequirement = item.EngramLevelRequirement;
			engramEntry.EngramPointsCost = item.EngramPointsCost;
			engramEntry.EngramHidden = item.EngramHidden;
			engramEntry.RemoveEngramPreReq = item.RemoveEngramPreReq;
		}
		base.IsEnabled = base.Count != 0;
		Sort<object>(AggregateIniValue.SortKeySelector);
	}

	public override IEnumerable<string> ToIniValues()
	{
		if (string.IsNullOrWhiteSpace(base.IniCollectionKey))
		{
			return from d in this
				where d.ShouldSave()
				select d.ToINIValue();
		}
		return from d in this
			where d.ShouldSave()
			select base.IniCollectionKey + "=" + d.ToINIValue();
	}
}
