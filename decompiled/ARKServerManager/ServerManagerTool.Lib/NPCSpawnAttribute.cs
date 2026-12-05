using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using ServerManagerTool.Enums;

namespace ServerManagerTool.Lib;

[DataContract]
[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public class NPCSpawnAttribute : Attribute
{
	[DataMember]
	public List<NPCSpawnContainerType> ContainerTypes;

	public NPCSpawnAttribute(NPCSpawnContainerType[] containerTypes)
	{
		ContainerTypes = containerTypes.ToList();
	}
}
