using System;
using System.Collections.Generic;
using System.Linq;
using ServerManagerTool.Common.Model;

namespace ServerManagerTool.Lib;

public class EngramAutoUnlockList : AggregateIniValueList<EngramAutoUnlock>
{
	public EngramAutoUnlockList(string aggregateValueName)
		: base(aggregateValueName, (Func<IEnumerable<EngramAutoUnlock>>)null)
	{
	}

	public override void FromIniValues(IEnumerable<string> iniValues)
	{
		IEnumerable<EngramAutoUnlock> source = iniValues?.Select(AggregateIniValue.FromINIValue<EngramAutoUnlock>);
		Clear();
		AddRange(source.Where((EngramAutoUnlock i) => !this.Any((EngramAutoUnlock e) => e.IsEquivalent(i))));
		foreach (EngramAutoUnlock item in source.Where((EngramAutoUnlock i) => this.Any((EngramAutoUnlock e) => e.IsEquivalent(i))))
		{
			this.FirstOrDefault((EngramAutoUnlock r) => r.IsEquivalent(item)).LevelToAutoUnlock = item.LevelToAutoUnlock;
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
