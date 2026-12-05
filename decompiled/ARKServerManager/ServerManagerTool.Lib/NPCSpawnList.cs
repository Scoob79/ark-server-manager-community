using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using ServerManagerTool.Common.Model;
using ServerManagerTool.Enums;
using ServerManagerTool.Interface;

namespace ServerManagerTool.Lib;

[DataContract]
public class NPCSpawnList<T> : AggregateIniValueList<T>, ISpawnIniValuesCollection where T : AggregateIniValue, new()
{
	public NPCSpawnList(string aggregateValueName)
		: base(aggregateValueName, (Func<IEnumerable<T>>)null)
	{
	}

	public override IEnumerable<string> ToIniValues()
	{
		throw new NotImplementedException();
	}

	public IEnumerable<string> ToIniValues(NPCSpawnContainerType containerType)
	{
		if (string.IsNullOrWhiteSpace(base.IniCollectionKey))
		{
			return from ISpawnIniValue d in this.Where((T d) => d.ShouldSave())
				select d.ToIniValue(containerType);
		}
		return from ISpawnIniValue d in this.Where((T d) => d.ShouldSave())
			select base.IniCollectionKey + "=" + d.ToIniValue(containerType);
	}
}
