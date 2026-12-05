using System;

namespace ServerManagerTool.Enums;

[Flags]
public enum PlayerFilterType
{
	None = 0,
	Offline = 1,
	Online = 2,
	Whitelisted = 8,
	Invalid = 0x10,
	Admin = 0x20
}
