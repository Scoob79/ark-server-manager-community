using System.Collections.Generic;
using ServerManagerTool.Enums;

namespace ServerManagerTool.Interface;

public interface ISpawnIniValuesCollection
{
	IEnumerable<string> ToIniValues(NPCSpawnContainerType containerType);
}
