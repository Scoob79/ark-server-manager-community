using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using ServerManagerTool.Common.Model;
using ServerManagerTool.Enums;
using ServerManagerTool.Interface;

namespace ServerManagerTool.Lib;

[DataContract]
public class NPCSpawnContainerList<T> : AggregateIniValueList<T>, ISpawnIniValuesCollection where T : AggregateIniValue, new()
{
	[DataMember]
	public NPCSpawnContainerType ContainerType { get; set; }

	public NPCSpawnContainerList(string aggregateValueName, NPCSpawnContainerType containerType)
		: base(aggregateValueName, (Func<IEnumerable<T>>)null)
	{
		ContainerType = containerType;
	}

	public override IEnumerable<string> ToIniValues()
	{
		return ToIniValues(ContainerType);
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
