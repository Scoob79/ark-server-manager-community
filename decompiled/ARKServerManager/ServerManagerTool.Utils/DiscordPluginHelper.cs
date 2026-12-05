using System.Collections.Generic;
using System.Linq;
using ServerManagerTool.Lib;
using ServerManagerTool.Plugin.Common.Lib;

namespace ServerManagerTool.Utils;

internal static class DiscordPluginHelper
{
	public static IList<Profile> FetchProfiles()
	{
		return ServerManager.Instance.Servers.Select((Server s) => new Profile
		{
			ProfileName = (s?.Profile?.ProfileName ?? string.Empty),
			InstallationFolder = (s?.Profile?.InstallDirectory ?? string.Empty)
		}).ToList();
	}
}
