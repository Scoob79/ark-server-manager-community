using System.ComponentModel;

namespace ServerManagerTool.Enums;

[DefaultValue(NPCSpawnContainerType.Override)]
public enum NPCSpawnContainerType
{
	Add = 1,
	Subtract,
	Override
}
