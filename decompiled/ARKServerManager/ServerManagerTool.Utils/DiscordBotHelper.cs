using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using QueryMaster;
using ServerManagerTool.Common.Enums;
using ServerManagerTool.Common.Extensions;
using ServerManagerTool.Common.Utils;
using ServerManagerTool.DiscordBot.Enums;
using ServerManagerTool.Enums;
using ServerManagerTool.Lib;
using WPFSharp.Globalizer;

namespace ServerManagerTool.Utils;

internal static class DiscordBotHelper
{
	private static readonly GlobalizedApplication _globalizer = GlobalizedApplication.Instance;

	private static bool _runningCommand = false;

	private static readonly Dictionary<string, CommandType> _currentProfileCommands = new Dictionary<string, CommandType>();

	public static bool HasRunningCommands => _currentProfileCommands.Count > 0;

	public static IList<string> HandleDiscordCommand(CommandType commandType, string serverId, string channelId, string profileIdOrAlias, CancellationToken token)
	{
		if (string.IsNullOrWhiteSpace(serverId) || string.IsNullOrWhiteSpace(channelId))
		{
			return null;
		}
		if (!serverId.Equals(Config.Default.DiscordBotServerId))
		{
			return new List<string>();
		}
		if (_runningCommand)
		{
			return new List<string> { _globalizer.GetResourceString("DiscordBot_CommandRunning") };
		}
		_runningCommand = true;
		try
		{
			switch (commandType)
			{
			case CommandType.Info:
				return GetServerInfo(channelId, profileIdOrAlias, token);
			case CommandType.List:
				return GetServerList(channelId, token);
			case CommandType.Status:
				return GetServerStatus(channelId, profileIdOrAlias, token);
			case CommandType.Backup:
				if (Config.Default.AllowDiscordBackup)
				{
					return BackupServer(channelId, profileIdOrAlias, token);
				}
				return new List<string> { string.Format(_globalizer.GetResourceString("DiscordBot_CommandNotEnabled"), commandType) };
			case CommandType.Restart:
				if (Config.Default.AllowDiscordRestart)
				{
					return StartServer(channelId, profileIdOrAlias, restart: true, token);
				}
				return new List<string> { string.Format(_globalizer.GetResourceString("DiscordBot_CommandNotEnabled"), commandType) };
			case CommandType.Shutdown:
				if (Config.Default.AllowDiscordShutdown)
				{
					return StopServer(channelId, profileIdOrAlias, shutdown: true, token);
				}
				return new List<string> { string.Format(_globalizer.GetResourceString("DiscordBot_CommandNotEnabled"), commandType) };
			case CommandType.Start:
				if (Config.Default.AllowDiscordStart)
				{
					return StartServer(channelId, profileIdOrAlias, restart: false, token);
				}
				return new List<string> { string.Format(_globalizer.GetResourceString("DiscordBot_CommandNotEnabled"), commandType) };
			case CommandType.Stop:
				if (Config.Default.AllowDiscordStop)
				{
					return StopServer(channelId, profileIdOrAlias, shutdown: false, token);
				}
				return new List<string> { string.Format(_globalizer.GetResourceString("DiscordBot_CommandNotEnabled"), commandType) };
			case CommandType.Update:
				if (Config.Default.AllowDiscordUpdate)
				{
					return UpdateServer(channelId, profileIdOrAlias, token);
				}
				return new List<string> { string.Format(_globalizer.GetResourceString("DiscordBot_CommandNotEnabled"), commandType) };
			default:
				return new List<string> { string.Format(_globalizer.GetResourceString("DiscordBot_CommandUnknown"), commandType) };
			}
		}
		catch (Exception ex)
		{
			string text = ((ex.InnerException == null) ? ex.Message : ex.InnerException.Message);
			return new string[1] { text };
		}
		finally
		{
			_runningCommand = false;
		}
	}

	public static string HandleTranslation(string translationKey)
	{
		string text;
		if (!string.IsNullOrWhiteSpace(translationKey))
		{
			text = _globalizer.GetResourceString(translationKey);
			if (text == null)
			{
				return translationKey;
			}
		}
		else
		{
			text = string.Empty;
		}
		return text;
	}

	private static IList<string> GetServerInfo(string channelId, string profileIdOrAlias, CancellationToken token)
	{
		if (string.IsNullOrWhiteSpace(profileIdOrAlias))
		{
			return new List<string> { string.Format(_globalizer.GetResourceString("DiscordBot_ProfileMissing"), CommandType.Info) };
		}
		List<ServerProfileSnapshot> profileList = new List<ServerProfileSnapshot>();
		List<string> responseList = new List<string>();
		TaskUtils.RunOnUIThreadAsync(delegate
		{
			IEnumerable<ServerManagerTool.Lib.Server> enumerable = ServerManager.Instance.Servers.Where((ServerManagerTool.Lib.Server s) => string.Equals(channelId, s.Profile.DiscordChannelId, StringComparison.OrdinalIgnoreCase) && (string.Equals(profileIdOrAlias, s.Profile.ProfileID, StringComparison.OrdinalIgnoreCase) || (!string.IsNullOrWhiteSpace(s.Profile.DiscordAlias) && string.Equals(profileIdOrAlias, s.Profile.DiscordAlias, StringComparison.OrdinalIgnoreCase)) || (!string.IsNullOrWhiteSpace(Config.Default.DiscordBotAllServersKeyword) && string.Equals(profileIdOrAlias, Config.Default.DiscordBotAllServersKeyword, StringComparison.OrdinalIgnoreCase)) || (s.Profile.AllowDiscordClusterAlias && string.Equals(profileIdOrAlias, s.Profile.CrossArkClusterId, StringComparison.OrdinalIgnoreCase))));
			if (enumerable.IsEmpty())
			{
				if (!string.IsNullOrWhiteSpace(Config.Default.DiscordBotAllServersKeyword) && string.Equals(profileIdOrAlias, Config.Default.DiscordBotAllServersKeyword, StringComparison.OrdinalIgnoreCase))
				{
					responseList.Add(_globalizer.GetResourceString("DiscordBot_NoChannelProfiles"));
				}
				else
				{
					responseList.Add(string.Format(_globalizer.GetResourceString("DiscordBot_ProfileNotFound"), profileIdOrAlias));
				}
				return;
			}
			foreach (ServerManagerTool.Lib.Server item in enumerable)
			{
				if (_currentProfileCommands.ContainsKey(item.Profile.ProfileID))
				{
					responseList.Add(string.Format(_globalizer.GetResourceString("DiscordBot_CommandRunningProfile"), _currentProfileCommands[item.Profile.ProfileID], item.Profile.ProfileName));
				}
				else
				{
					ServerStatus status = item.Runtime.Status;
					if ((uint)status <= 3u || (uint)(status - 5) <= 1u)
					{
						responseList.Add(string.Format(_globalizer.GetResourceString("DiscordBot_ProfileBadStatus"), item.Profile.ProfileName, item.Runtime.StatusString));
					}
					else
					{
						_currentProfileCommands.Add(item.Profile.ProfileID, CommandType.Info);
						profileList.Add(ServerProfileSnapshot.Create(item.Profile));
					}
				}
			}
		}).Wait(token);
		foreach (ServerProfileSnapshot item2 in profileList)
		{
			try
			{
				using QueryMaster.Server server = ServerQuery.GetServerInstance(EngineType.Source, new IPEndPoint(item2.ServerIPAddress, item2.QueryPort), false);
				ServerInfo serverInfo = server?.GetInfo();
				if (serverInfo == null)
				{
					responseList.Add(string.Format(_globalizer.GetResourceString("DiscordBot_InfoFailed"), item2.ServerName));
				}
				else
				{
					string text = _globalizer.GetResourceString("Map_" + serverInfo.Map) ?? serverInfo.Map;
					responseList.Add("```" + serverInfo.Name + "\n" + _globalizer.GetResourceString("DiscordBot_MapLabel") + " " + text + "\n" + string.Format("{0} {1} / {2}```", _globalizer.GetResourceString("ServerSettings_PlayersLabel"), serverInfo.Players, serverInfo.MaxPlayers));
				}
			}
			catch (Exception)
			{
				responseList.Add(string.Format(_globalizer.GetResourceString("DiscordBot_InfoFailed"), item2.ServerName));
			}
			_currentProfileCommands.Remove(item2.ProfileId);
		}
		return responseList;
	}

	private static IList<string> GetServerList(string channelId, CancellationToken token)
	{
		List<string> responseList = new List<string>();
		TaskUtils.RunOnUIThreadAsync(delegate
		{
			IEnumerable<ServerManagerTool.Lib.Server> enumerable = ServerManager.Instance.Servers.Where((ServerManagerTool.Lib.Server s) => string.Equals(channelId, s.Profile.DiscordChannelId, StringComparison.OrdinalIgnoreCase));
			if (enumerable.IsEmpty())
			{
				responseList.Add(_globalizer.GetResourceString("DiscordBot_NoChannelProfiles"));
				return;
			}
			responseList.Add(string.Format("**{0}** {1}", _globalizer.GetResourceString("DiscordBot_CountLabel"), enumerable.Count()));
			foreach (ServerManagerTool.Lib.Server item in enumerable)
			{
				responseList.Add("```" + _globalizer.GetResourceString("ServerSettings_ProfileLabel") + " " + item.Profile.ProfileName + "\n" + _globalizer.GetResourceString("ServerSettings_ProfileIdLabel") + " " + item.Profile.ProfileID + "\n" + (string.IsNullOrWhiteSpace(item.Profile.DiscordAlias) ? "" : (_globalizer.GetResourceString("ServerSettings_DiscordAliasLabel") + " " + item.Profile.DiscordAlias + "\n")) + _globalizer.GetResourceString("ServerSettings_ServerNameLabel") + " " + item.Profile.ServerName + "```");
			}
		}).Wait(token);
		return responseList;
	}

	private static IList<string> GetServerStatus(string channelId, string profileIdOrAlias, CancellationToken token)
	{
		if (string.IsNullOrWhiteSpace(profileIdOrAlias))
		{
			return new List<string> { string.Format(_globalizer.GetResourceString("DiscordBot_ProfileMissing"), CommandType.Info) };
		}
		List<string> responseList = new List<string>();
		TaskUtils.RunOnUIThreadAsync(delegate
		{
			IEnumerable<ServerManagerTool.Lib.Server> enumerable = ServerManager.Instance.Servers.Where((ServerManagerTool.Lib.Server s) => string.Equals(channelId, s.Profile.DiscordChannelId, StringComparison.OrdinalIgnoreCase) && (string.Equals(profileIdOrAlias, s.Profile.ProfileID, StringComparison.OrdinalIgnoreCase) || (!string.IsNullOrWhiteSpace(s.Profile.DiscordAlias) && string.Equals(profileIdOrAlias, s.Profile.DiscordAlias, StringComparison.OrdinalIgnoreCase)) || (!string.IsNullOrWhiteSpace(Config.Default.DiscordBotAllServersKeyword) && string.Equals(profileIdOrAlias, Config.Default.DiscordBotAllServersKeyword, StringComparison.OrdinalIgnoreCase)) || (s.Profile.AllowDiscordClusterAlias && string.Equals(profileIdOrAlias, s.Profile.CrossArkClusterId, StringComparison.OrdinalIgnoreCase))));
			if (enumerable.IsEmpty())
			{
				if (!string.IsNullOrWhiteSpace(Config.Default.DiscordBotAllServersKeyword) && string.Equals(profileIdOrAlias, Config.Default.DiscordBotAllServersKeyword, StringComparison.OrdinalIgnoreCase))
				{
					responseList.Add(_globalizer.GetResourceString("DiscordBot_NoChannelProfiles"));
				}
				else
				{
					responseList.Add(string.Format(_globalizer.GetResourceString("DiscordBot_ProfileNotFound"), profileIdOrAlias));
				}
				return;
			}
			responseList.Add(string.Format("**{0}** {1}", _globalizer.GetResourceString("DiscordBot_CountLabel"), enumerable.Count()));
			foreach (ServerManagerTool.Lib.Server item in enumerable)
			{
				responseList.Add("```" + _globalizer.GetResourceString("ServerSettings_ProfileLabel") + " " + item.Profile.ProfileName + "\n" + _globalizer.GetResourceString("ServerSettings_ProfileIdLabel") + " " + item.Profile.ProfileID + "\n" + (string.IsNullOrWhiteSpace(item.Profile.DiscordAlias) ? "" : (_globalizer.GetResourceString("ServerSettings_DiscordAliasLabel") + " " + item.Profile.DiscordAlias + "\n")) + _globalizer.GetResourceString("ServerSettings_ServerNameLabel") + " " + item.Profile.ServerName + "\n" + _globalizer.GetResourceString("ServerSettings_StatusLabel") + " " + item.Runtime.StatusString + "\n" + _globalizer.GetResourceString("ServerSettings_AvailabilityLabel") + " " + _globalizer.GetResourceString($"ServerSettings_Availability_{item.Runtime.Availability}") + "```");
			}
		}).Wait(token);
		return responseList;
	}

	private static IList<string> BackupServer(string channelId, string profileIdOrAlias, CancellationToken token)
	{
		if (string.IsNullOrWhiteSpace(profileIdOrAlias))
		{
			return new List<string> { string.Format(_globalizer.GetResourceString("DiscordBot_ProfileMissing"), CommandType.Backup) };
		}
		List<ServerProfileSnapshot> profileList = new List<ServerProfileSnapshot>();
		List<string> responseList = new List<string>();
		TaskUtils.RunOnUIThreadAsync(delegate
		{
			IEnumerable<ServerManagerTool.Lib.Server> enumerable = ServerManager.Instance.Servers.Where((ServerManagerTool.Lib.Server s) => string.Equals(channelId, s.Profile.DiscordChannelId, StringComparison.OrdinalIgnoreCase) && (string.Equals(profileIdOrAlias, s.Profile.ProfileID, StringComparison.OrdinalIgnoreCase) || (!string.IsNullOrWhiteSpace(s.Profile.DiscordAlias) && string.Equals(profileIdOrAlias, s.Profile.DiscordAlias, StringComparison.OrdinalIgnoreCase)) || (!string.IsNullOrWhiteSpace(Config.Default.DiscordBotAllServersKeyword) && string.Equals(profileIdOrAlias, Config.Default.DiscordBotAllServersKeyword, StringComparison.OrdinalIgnoreCase)) || (s.Profile.AllowDiscordClusterAlias && string.Equals(profileIdOrAlias, s.Profile.CrossArkClusterId, StringComparison.OrdinalIgnoreCase))));
			if (enumerable.IsEmpty())
			{
				if (!string.IsNullOrWhiteSpace(Config.Default.DiscordBotAllServersKeyword) && string.Equals(profileIdOrAlias, Config.Default.DiscordBotAllServersKeyword, StringComparison.OrdinalIgnoreCase))
				{
					responseList.Add(_globalizer.GetResourceString("DiscordBot_NoChannelProfiles"));
				}
				else
				{
					responseList.Add(string.Format(_globalizer.GetResourceString("DiscordBot_ProfileNotFound"), profileIdOrAlias));
				}
				return;
			}
			foreach (ServerManagerTool.Lib.Server item in enumerable)
			{
				if (!item.Profile.AllowDiscordBackup)
				{
					responseList.Add(string.Format(_globalizer.GetResourceString("DiscordBot_CommandDisabledProfile"), CommandType.Backup, item.Profile.ProfileName));
				}
				else if (_currentProfileCommands.ContainsKey(item.Profile.ProfileID))
				{
					responseList.Add(string.Format(_globalizer.GetResourceString("DiscordBot_CommandRunningProfile"), _currentProfileCommands[item.Profile.ProfileID], item.Profile.ProfileName));
				}
				else
				{
					switch (item.Runtime.Status)
					{
					case ServerStatus.Unknown:
					case ServerStatus.Stopping:
					case ServerStatus.Initializing:
					case ServerStatus.Updating:
					case ServerStatus.Uninstalled:
						responseList.Add(string.Format(_globalizer.GetResourceString("DiscordBot_ProfileBadStatus"), item.Profile.ProfileName, item.Runtime.StatusString));
						break;
					default:
						_currentProfileCommands.Add(item.Profile.ProfileID, CommandType.Backup);
						profileList.Add(ServerProfileSnapshot.Create(item.Profile));
						break;
					}
				}
			}
		}).Wait(token);
		foreach (ServerProfileSnapshot profile in profileList)
		{
			ServerApp app = new ServerApp(resetStartTime: true)
			{
				OutputLogs = false,
				SendAlerts = true,
				SendEmails = false,
				ServerProcess = ServerProcessType.Backup,
				ServerStatusChangeCallback = delegate(ServerStatus serverStatus)
				{
					TaskUtils.RunOnUIThreadAsync(delegate
					{
						ServerManager.Instance.Servers.FirstOrDefault((ServerManagerTool.Lib.Server s) => string.Equals(profile.ProfileId, s.Profile.ProfileID, StringComparison.OrdinalIgnoreCase))?.Runtime.UpdateServerStatus(serverStatus, serverStatus != ServerStatus.Unknown);
					}).Wait(token);
				}
			};
			Task.Run(delegate
			{
				app.PerformProfileBackup(profile, token);
				_currentProfileCommands.Remove(profile.ProfileId);
			}, token);
			responseList.Add(string.Format(_globalizer.GetResourceString("DiscordBot_BackupRequested"), profile.ServerName));
		}
		return responseList;
	}

	private static IList<string> StartServer(string channelId, string profileIdOrAlias, bool restart, CancellationToken token)
	{
		if (string.IsNullOrWhiteSpace(profileIdOrAlias))
		{
			return new List<string> { string.Format(_globalizer.GetResourceString("DiscordBot_ProfileMissing"), restart ? CommandType.Restart : CommandType.Start) };
		}
		List<ServerProfileSnapshot> profileList = new List<ServerProfileSnapshot>();
		List<string> responseList = new List<string>();
		TaskUtils.RunOnUIThreadAsync(delegate
		{
			IEnumerable<ServerManagerTool.Lib.Server> enumerable = ServerManager.Instance.Servers.Where((ServerManagerTool.Lib.Server s) => string.Equals(channelId, s.Profile.DiscordChannelId, StringComparison.OrdinalIgnoreCase) && (string.Equals(profileIdOrAlias, s.Profile.ProfileID, StringComparison.OrdinalIgnoreCase) || (!string.IsNullOrWhiteSpace(s.Profile.DiscordAlias) && string.Equals(profileIdOrAlias, s.Profile.DiscordAlias, StringComparison.OrdinalIgnoreCase)) || (!string.IsNullOrWhiteSpace(Config.Default.DiscordBotAllServersKeyword) && string.Equals(profileIdOrAlias, Config.Default.DiscordBotAllServersKeyword, StringComparison.OrdinalIgnoreCase)) || (s.Profile.AllowDiscordClusterAlias && string.Equals(profileIdOrAlias, s.Profile.CrossArkClusterId, StringComparison.OrdinalIgnoreCase))));
			if (enumerable.IsEmpty())
			{
				if (!string.IsNullOrWhiteSpace(Config.Default.DiscordBotAllServersKeyword) && string.Equals(profileIdOrAlias, Config.Default.DiscordBotAllServersKeyword, StringComparison.OrdinalIgnoreCase))
				{
					responseList.Add(_globalizer.GetResourceString("DiscordBot_NoChannelProfiles"));
				}
				else
				{
					responseList.Add(string.Format(_globalizer.GetResourceString("DiscordBot_ProfileNotFound"), profileIdOrAlias));
				}
				return;
			}
			foreach (ServerManagerTool.Lib.Server item2 in enumerable)
			{
				if (restart && !item2.Profile.AllowDiscordRestart)
				{
					responseList.Add(string.Format(_globalizer.GetResourceString("DiscordBot_CommandDisabledProfile"), CommandType.Restart, item2.Profile.ProfileName));
				}
				else if (!restart && !item2.Profile.AllowDiscordStart)
				{
					responseList.Add(string.Format(_globalizer.GetResourceString("DiscordBot_CommandDisabledProfile"), CommandType.Start, item2.Profile.ProfileName));
				}
				else if (_currentProfileCommands.ContainsKey(item2.Profile.ProfileID))
				{
					responseList.Add(string.Format(_globalizer.GetResourceString("DiscordBot_CommandRunningProfile"), _currentProfileCommands[item2.Profile.ProfileID], item2.Profile.ProfileName));
				}
				else
				{
					switch (item2.Runtime.Status)
					{
					case ServerStatus.Unknown:
					case ServerStatus.Stopping:
					case ServerStatus.Initializing:
					case ServerStatus.Uninstalled:
						responseList.Add(string.Format(_globalizer.GetResourceString("DiscordBot_ProfileBadStatus"), item2.Profile.ProfileName, item2.Runtime.StatusString));
						continue;
					case ServerStatus.Running:
						if (!restart)
						{
							responseList.Add(string.Format(_globalizer.GetResourceString("DiscordBot_ProfileBadStatus"), item2.Profile.ProfileName, item2.Runtime.StatusString));
							continue;
						}
						break;
					case ServerStatus.Updating:
						responseList.Add(string.Format(_globalizer.GetResourceString("DiscordBot_ProfileUpdating"), item2.Profile.ProfileName));
						continue;
					}
					_currentProfileCommands.Add(item2.Profile.ProfileID, restart ? CommandType.Restart : CommandType.Start);
					ServerProfileSnapshot item = ServerProfileSnapshot.Create(item2.Profile);
					profileList.Add(item);
				}
			}
		}).Wait(token);
		foreach (ServerProfileSnapshot profile in profileList)
		{
			ServerApp app = new ServerApp(resetStartTime: true)
			{
				OutputLogs = false,
				SendAlerts = true,
				SendEmails = false,
				ServerProcess = ServerProcessType.Restart,
				RestartIfShutdown = true,
				ServerStatusChangeCallback = delegate(ServerStatus serverStatus)
				{
					TaskUtils.RunOnUIThreadAsync(delegate
					{
						ServerManager.Instance.Servers.FirstOrDefault((ServerManagerTool.Lib.Server s) => string.Equals(profile.ProfileId, s.Profile.ProfileID, StringComparison.OrdinalIgnoreCase))?.Runtime.UpdateServerStatus(serverStatus, serverStatus != ServerStatus.Unknown);
					}).Wait(token);
				}
			};
			Task.Run(delegate
			{
				app.PerformProfileShutdown(profile, performRestart: true, ServerUpdateType.None, checkGracePeriod: false, steamCmdRemoveQuit: false, token);
				_currentProfileCommands.Remove(profile.ProfileId);
			}, token);
			if (restart)
			{
				responseList.Add(string.Format(_globalizer.GetResourceString("DiscordBot_RestartRequested"), profile.ServerName));
			}
			else
			{
				responseList.Add(string.Format(_globalizer.GetResourceString("DiscordBot_StartRequested"), profile.ServerName));
			}
		}
		return responseList;
	}

	private static IList<string> StopServer(string channelId, string profileIdOrAlias, bool shutdown, CancellationToken token)
	{
		if (string.IsNullOrWhiteSpace(profileIdOrAlias))
		{
			return new List<string> { string.Format(_globalizer.GetResourceString("DiscordBot_ProfileMissing"), shutdown ? CommandType.Shutdown : CommandType.Stop) };
		}
		List<ServerProfileSnapshot> profileList = new List<ServerProfileSnapshot>();
		List<string> responseList = new List<string>();
		TaskUtils.RunOnUIThreadAsync(delegate
		{
			IEnumerable<ServerManagerTool.Lib.Server> enumerable = ServerManager.Instance.Servers.Where((ServerManagerTool.Lib.Server s) => string.Equals(channelId, s.Profile.DiscordChannelId, StringComparison.OrdinalIgnoreCase) && (string.Equals(profileIdOrAlias, s.Profile.ProfileID, StringComparison.OrdinalIgnoreCase) || (!string.IsNullOrWhiteSpace(s.Profile.DiscordAlias) && string.Equals(profileIdOrAlias, s.Profile.DiscordAlias, StringComparison.OrdinalIgnoreCase)) || (!string.IsNullOrWhiteSpace(Config.Default.DiscordBotAllServersKeyword) && string.Equals(profileIdOrAlias, Config.Default.DiscordBotAllServersKeyword, StringComparison.OrdinalIgnoreCase)) || (s.Profile.AllowDiscordClusterAlias && string.Equals(profileIdOrAlias, s.Profile.CrossArkClusterId, StringComparison.OrdinalIgnoreCase))));
			if (enumerable.IsEmpty())
			{
				if (!string.IsNullOrWhiteSpace(Config.Default.DiscordBotAllServersKeyword) && string.Equals(profileIdOrAlias, Config.Default.DiscordBotAllServersKeyword, StringComparison.OrdinalIgnoreCase))
				{
					responseList.Add(_globalizer.GetResourceString("DiscordBot_NoChannelProfiles"));
				}
				else
				{
					responseList.Add(string.Format(_globalizer.GetResourceString("DiscordBot_ProfileNotFound"), profileIdOrAlias));
				}
				return;
			}
			foreach (ServerManagerTool.Lib.Server item in enumerable)
			{
				if (shutdown && !item.Profile.AllowDiscordShutdown)
				{
					responseList.Add(string.Format(_globalizer.GetResourceString("DiscordBot_CommandDisabledProfile"), CommandType.Shutdown, item.Profile.ProfileName));
				}
				else if (!shutdown && !item.Profile.AllowDiscordStop)
				{
					responseList.Add(string.Format(_globalizer.GetResourceString("DiscordBot_CommandDisabledProfile"), CommandType.Stop, item.Profile.ProfileName));
				}
				else if (_currentProfileCommands.ContainsKey(item.Profile.ProfileID))
				{
					responseList.Add(string.Format(_globalizer.GetResourceString("DiscordBot_CommandRunningProfile"), _currentProfileCommands[item.Profile.ProfileID], item.Profile.ProfileName));
				}
				else
				{
					switch (item.Runtime.Status)
					{
					case ServerStatus.Unknown:
					case ServerStatus.Stopping:
					case ServerStatus.Stopped:
					case ServerStatus.Initializing:
					case ServerStatus.Uninstalled:
						responseList.Add(string.Format(_globalizer.GetResourceString("DiscordBot_ProfileBadStatus"), item.Profile.ProfileName, item.Runtime.StatusString));
						break;
					case ServerStatus.Updating:
						responseList.Add(string.Format(_globalizer.GetResourceString("DiscordBot_ProfileUpdating"), item.Profile.ProfileName));
						break;
					default:
						_currentProfileCommands.Add(item.Profile.ProfileID, shutdown ? CommandType.Shutdown : CommandType.Stop);
						profileList.Add(ServerProfileSnapshot.Create(item.Profile));
						break;
					}
				}
			}
		}).Wait(token);
		foreach (ServerProfileSnapshot profile in profileList)
		{
			ServerApp app = new ServerApp(resetStartTime: true)
			{
				BackupWorldFile = shutdown,
				OutputLogs = false,
				PerformWorldSave = shutdown,
				SendAlerts = true,
				SendEmails = false,
				ServerProcess = (shutdown ? ServerProcessType.Shutdown : ServerProcessType.Stop),
				RestartIfShutdown = false,
				ServerStatusChangeCallback = delegate(ServerStatus serverStatus)
				{
					TaskUtils.RunOnUIThreadAsync(delegate
					{
						ServerManager.Instance.Servers.FirstOrDefault((ServerManagerTool.Lib.Server s) => string.Equals(profile.ProfileId, s.Profile.ProfileID, StringComparison.OrdinalIgnoreCase))?.Runtime.UpdateServerStatus(serverStatus, serverStatus != ServerStatus.Unknown);
					}).Wait(token);
				}
			};
			if (!shutdown)
			{
				app.ShutdownInterval = 0;
			}
			Task.Run(delegate
			{
				app.PerformProfileShutdown(profile, performRestart: false, ServerUpdateType.None, checkGracePeriod: false, steamCmdRemoveQuit: false, token);
				_currentProfileCommands.Remove(profile.ProfileId);
			}, token);
			if (shutdown)
			{
				responseList.Add(string.Format(_globalizer.GetResourceString("DiscordBot_ShutdownRequested"), profile.ServerName));
			}
			else
			{
				responseList.Add(string.Format(_globalizer.GetResourceString("DiscordBot_StopRequested"), profile.ServerName));
			}
		}
		return responseList;
	}

	private static IList<string> UpdateServer(string channelId, string profileIdOrAlias, CancellationToken token)
	{
		if (string.IsNullOrWhiteSpace(profileIdOrAlias))
		{
			return new List<string> { string.Format(_globalizer.GetResourceString("DiscordBot_ProfileMissing"), CommandType.Update) };
		}
		List<ServerProfileSnapshot> profileList = new List<ServerProfileSnapshot>();
		List<string> responseList = new List<string>();
		TaskUtils.RunOnUIThreadAsync(delegate
		{
			IEnumerable<ServerManagerTool.Lib.Server> enumerable = ServerManager.Instance.Servers.Where((ServerManagerTool.Lib.Server s) => string.Equals(channelId, s.Profile.DiscordChannelId, StringComparison.OrdinalIgnoreCase) && (string.Equals(profileIdOrAlias, s.Profile.ProfileID, StringComparison.OrdinalIgnoreCase) || (!string.IsNullOrWhiteSpace(s.Profile.DiscordAlias) && string.Equals(profileIdOrAlias, s.Profile.DiscordAlias, StringComparison.OrdinalIgnoreCase)) || (!string.IsNullOrWhiteSpace(Config.Default.DiscordBotAllServersKeyword) && string.Equals(profileIdOrAlias, Config.Default.DiscordBotAllServersKeyword, StringComparison.OrdinalIgnoreCase)) || (s.Profile.AllowDiscordClusterAlias && string.Equals(profileIdOrAlias, s.Profile.CrossArkClusterId, StringComparison.OrdinalIgnoreCase))));
			if (enumerable.IsEmpty())
			{
				if (!string.IsNullOrWhiteSpace(Config.Default.DiscordBotAllServersKeyword) && string.Equals(profileIdOrAlias, Config.Default.DiscordBotAllServersKeyword, StringComparison.OrdinalIgnoreCase))
				{
					responseList.Add(_globalizer.GetResourceString("DiscordBot_NoChannelProfiles"));
				}
				else
				{
					responseList.Add(string.Format(_globalizer.GetResourceString("DiscordBot_ProfileNotFound"), profileIdOrAlias));
				}
				return;
			}
			foreach (ServerManagerTool.Lib.Server item2 in enumerable)
			{
				if (!item2.Profile.AllowDiscordUpdate)
				{
					responseList.Add(string.Format(_globalizer.GetResourceString("DiscordBot_CommandDisabledProfile"), CommandType.Update, item2.Profile.ProfileName));
				}
				else if (_currentProfileCommands.ContainsKey(item2.Profile.ProfileID))
				{
					responseList.Add(string.Format(_globalizer.GetResourceString("DiscordBot_CommandRunningProfile"), _currentProfileCommands[item2.Profile.ProfileID], item2.Profile.ProfileName));
				}
				else
				{
					switch (item2.Runtime.Status)
					{
					case ServerStatus.Unknown:
					case ServerStatus.Stopping:
					case ServerStatus.Initializing:
						responseList.Add(string.Format(_globalizer.GetResourceString("DiscordBot_ProfileBadStatus"), item2.Profile.ProfileName, item2.Runtime.StatusString));
						break;
					case ServerStatus.Updating:
						responseList.Add(string.Format(_globalizer.GetResourceString("DiscordBot_ProfileUpdating"), item2.Profile.ProfileName));
						break;
					default:
					{
						_currentProfileCommands.Add(item2.Profile.ProfileID, CommandType.Update);
						ServerProfileSnapshot item = ServerProfileSnapshot.Create(item2.Profile);
						profileList.Add(item);
						break;
					}
					}
				}
			}
		}).Wait(token);
		foreach (ServerProfileSnapshot profile in profileList)
		{
			ServerApp app = new ServerApp(resetStartTime: true)
			{
				OutputLogs = false,
				SendAlerts = true,
				SendEmails = false,
				ServerProcess = ServerProcessType.Update,
				RestartIfShutdown = false,
				ServerStatusChangeCallback = delegate(ServerStatus serverStatus)
				{
					TaskUtils.RunOnUIThreadAsync(delegate
					{
						ServerManager.Instance.Servers.FirstOrDefault((ServerManagerTool.Lib.Server s) => string.Equals(profile.ProfileId, s.Profile.ProfileID, StringComparison.OrdinalIgnoreCase))?.Runtime.UpdateServerStatus(serverStatus, serverStatus != ServerStatus.Unknown);
					}).Wait(token);
				}
			};
			Task.Run(delegate
			{
				app.PerformProfileShutdown(profile, performRestart: true, ServerUpdateType.ServerAndMods, checkGracePeriod: false, steamCmdRemoveQuit: false, token);
				_currentProfileCommands.Remove(profile.ProfileId);
			}, token);
			responseList.Add(string.Format(_globalizer.GetResourceString("DiscordBot_UpdateRequested"), profile.ServerName));
		}
		return responseList;
	}
}
