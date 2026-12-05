using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using ServerManagerTool.Common.Model;

namespace ServerManagerTool.Lib;

[DataContract]
public class ResourceClassMultiplierList : AggregateIniValueList<ResourceClassMultiplier>
{
	public ResourceClassMultiplierList(string aggregateValueName, Func<IEnumerable<ResourceClassMultiplier>> resetFunc)
		: base(aggregateValueName, resetFunc)
	{
	}

	public override void FromIniValues(IEnumerable<string> iniValues)
	{
		IEnumerable<ResourceClassMultiplier> source = iniValues?.Select(AggregateIniValue.FromINIValue<ResourceClassMultiplier>);
		Clear();
		if (_resetFunc != null)
		{
			AddRange(_resetFunc());
		}
		AddRange(source.Where((ResourceClassMultiplier i) => !this.Any((ResourceClassMultiplier r) => r.IsEquivalent(i))));
		foreach (ResourceClassMultiplier item in source.Where((ResourceClassMultiplier i) => this.Any((ResourceClassMultiplier r) => r.IsEquivalent(i))))
		{
			this.FirstOrDefault((ResourceClassMultiplier r) => r.IsEquivalent(item)).Multiplier = item.Multiplier;
		}
		base.IsEnabled = this.Any((ResourceClassMultiplier d) => d.ShouldSave());
		Sort<object>(AggregateIniValue.SortKeySelector);
	}

	public override void Reset()
	{
		Clear();
		if (_resetFunc != null)
		{
			AddRange(_resetFunc());
		}
		base.IsEnabled = this.Any((ResourceClassMultiplier d) => d.ShouldSave());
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
