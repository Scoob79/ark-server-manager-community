using System.Diagnostics;
using QueryMaster;
using ServerManagerTool.Common.Enums;

namespace ServerManagerTool.Lib;

public struct ServerStatusUpdate
{
	public Process Process;

	public WatcherServerStatus Status;

	public ServerInfo ServerInfo;

	public int OnlinePlayerCount;
}
