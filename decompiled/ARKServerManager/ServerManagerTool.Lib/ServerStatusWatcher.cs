using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;
using NLog;
using Newtonsoft.Json.Linq;
using QueryMaster;
using ServerManagerTool.Common.Enums;
using ServerManagerTool.Common.Utils;
using ServerManagerTool.Enums;

namespace ServerManagerTool.Lib;

public class ServerStatusWatcher
{
	private static readonly Logger Logger;

	private readonly List<ServerStatusUpdateRegistration> _serverRegistrations = new List<ServerStatusUpdateRegistration>();

	private readonly ActionBlock<Func<Task>> _eventQueue;

	private readonly Dictionary<string, DateTime> _nextExternalStatusQuery = new Dictionary<string, DateTime>();

	public static ServerStatusWatcher Instance { get; private set; }

	static ServerStatusWatcher()
	{
		Logger = LogManager.GetCurrentClassLogger();
		Instance = new ServerStatusWatcher();
	}

	private ServerStatusWatcher()
	{
		_eventQueue = new ActionBlock<Func<Task>>(async delegate(Func<Task> f)
		{
			await f();
		}, new ExecutionDataflowBlockOptions
		{
			MaxDegreeOfParallelism = 1
		});
		_eventQueue.Post(DoUpdateAsync);
	}

	public IAsyncDisposable RegisterForUpdates(string installDirectory, string profileId, IPEndPoint localEndpoint, IPEndPoint steamEndpoint, Action<IAsyncDisposable, ServerStatusUpdate> updateCallback)
	{
		ServerStatusUpdateRegistration registration = new ServerStatusUpdateRegistration
		{
			InstallDirectory = installDirectory,
			ProfileId = profileId,
			LocalEndpoint = localEndpoint,
			PublicEndpoint = steamEndpoint,
			UpdateCallback = updateCallback
		};
		registration.UnregisterAction = async delegate
		{
			TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();
			_eventQueue.Post(delegate
			{
				if (_serverRegistrations.Contains(registration))
				{
					Logger.Debug(string.Format("{0} Removing registration for L:{1} P:{2}", "RegisterForUpdates", registration.LocalEndpoint, registration.PublicEndpoint));
					_serverRegistrations.Remove(registration);
				}
				tcs.TrySetResult(result: true);
				return Task.FromResult(result: true);
			});
			await tcs.Task;
		};
		_eventQueue.Post(delegate
		{
			if (!_serverRegistrations.Contains(registration))
			{
				Logger.Debug(string.Format("{0} Adding registration for L:{1} P:{2}", "RegisterForUpdates", registration.LocalEndpoint, registration.PublicEndpoint));
				_serverRegistrations.Add(registration);
				string key = registration.PublicEndpoint.ToString();
				_nextExternalStatusQuery[key] = DateTime.MinValue;
			}
			return Task.FromResult(result: true);
		});
		return registration;
	}

	private async Task DoUpdateAsync()
	{
		try
		{
			foreach (ServerStatusUpdateRegistration registration in _serverRegistrations)
			{
				ServerStatusUpdate statusUpdate = default(ServerStatusUpdate);
				try
				{
					Logger.Info(string.Format("{0} Start: {1}, {2}", "DoUpdateAsync", registration.LocalEndpoint, registration.PublicEndpoint));
					statusUpdate = await DoServerStatusUpdateAsync(registration);
					PostServerStatusUpdate(registration, statusUpdate);
				}
				catch (Exception ex)
				{
					Logger.Error("DoUpdateAsync - Exception in local update. " + ex.Message + "\r\n" + ex.StackTrace);
					Debugger.Break();
				}
				finally
				{
					Logger.Info(string.Format("{0} End: {1}, {2}, Status: {3}", "DoUpdateAsync", registration.LocalEndpoint, registration.PublicEndpoint, statusUpdate.Status));
				}
			}
		}
		finally
		{
			Task.Delay(Config.Default.ServerStatusWatcher_LocalStatusQueryDelay).ContinueWith((Task _) => _eventQueue.Post(DoUpdateAsync)).DoNotWait();
		}
	}

	private async Task<ServerStatusUpdate> DoServerStatusUpdateAsync(ServerStatusUpdateRegistration registration)
	{
		string registrationKey = registration.PublicEndpoint.ToString();
		Process process;
		switch (GetServerProcessStatus(registration, out process))
		{
		case ServerProcessStatus.NotInstalled:
			return new ServerStatusUpdate
			{
				Status = WatcherServerStatus.NotInstalled
			};
		case ServerProcessStatus.Stopped:
			return new ServerStatusUpdate
			{
				Status = WatcherServerStatus.Stopped
			};
		case ServerProcessStatus.Unknown:
			return new ServerStatusUpdate
			{
				Status = WatcherServerStatus.Unknown
			};
		default:
			Debugger.Break();
			break;
		case ServerProcessStatus.Running:
			break;
		}
		WatcherServerStatus currentStatus = WatcherServerStatus.Initializing;
		Logger.Info(string.Format("{0} Checking server local (directly) status at {1}", "DoServerStatusUpdateAsync", registration.LocalEndpoint));
		if (GetLocalNetworkStatus(registration.LocalEndpoint, out var localInfo, out var onlinePlayerCount))
		{
			currentStatus = WatcherServerStatus.LocalSuccess;
			Logger.Info(string.Format("{0} Checking server public (directly) status at {1}", "DoServerStatusUpdateAsync", registration.PublicEndpoint));
			if (GetPublicNetworkStatusDirectly(registration.PublicEndpoint))
			{
				_nextExternalStatusQuery[registrationKey] = DateTime.MinValue;
				currentStatus = WatcherServerStatus.Published;
			}
			else if (!string.IsNullOrWhiteSpace(Config.Default.ServerStatusUrlFormat))
			{
				DateTime dateTime = (_nextExternalStatusQuery.ContainsKey(registrationKey) ? _nextExternalStatusQuery[registrationKey] : DateTime.MinValue);
				if (DateTime.Now >= dateTime)
				{
					Logger.Info(string.Format("{0} Checking server public (externally) status at {1}", "DoServerStatusUpdateAsync", registration.PublicEndpoint));
					bool num = await GetPublicNetworkStatusViaAPIAsync(new Uri(string.Format(Config.Default.ServerStatusUrlFormat, Config.Default.ServerManagerCode, App.Instance.Version, registration.PublicEndpoint.Address, registration.PublicEndpoint.Port)), registration.PublicEndpoint);
					int num2 = (num ? Config.Default.ServerStatusWatcher_RemoteStatusQueryDelay : 15000);
					_nextExternalStatusQuery[registrationKey] = DateTime.Now.AddMilliseconds(num2);
					if (num)
					{
						currentStatus = WatcherServerStatus.ExternalSuccess;
					}
				}
				else
				{
					currentStatus = WatcherServerStatus.ExternalSkipped;
				}
			}
		}
		return await Task.FromResult(new ServerStatusUpdate
		{
			Process = process,
			Status = currentStatus,
			ServerInfo = localInfo,
			OnlinePlayerCount = onlinePlayerCount
		});
	}

	private static ServerProcessStatus GetServerProcessStatus(ServerStatusUpdateRegistration updateContext, out Process serverProcess)
	{
		serverProcess = null;
		if (string.IsNullOrWhiteSpace(updateContext.InstallDirectory))
		{
			return ServerProcessStatus.NotInstalled;
		}
		string text = Path.Combine(updateContext.InstallDirectory, Config.Default.ServerBinaryRelativePath, Config.Default.ServerExe);
		if (!File.Exists(text))
		{
			return ServerProcessStatus.NotInstalled;
		}
		try
		{
			Process[] processesByName = Process.GetProcessesByName(Config.Default.ServerProcessName);
			foreach (Process process in processesByName)
			{
				string text2 = ProcessUtils.GetCommandLineForProcess(process.Id)?.ToLower();
				if (text2 == null || (!text2.StartsWith(text, StringComparison.OrdinalIgnoreCase) && !text2.StartsWith("\"" + text + "\"", StringComparison.OrdinalIgnoreCase)))
				{
					continue;
				}
				string value = string.Format(Config.Default.ServerCommandLineArgsMatchFormat, updateContext.LocalEndpoint.Port).ToLower();
				if (!text2.Contains(value))
				{
					continue;
				}
				string value2 = string.Format(Config.Default.ServerCommandLineArgsIPMatchFormat, string.Empty).ToLower();
				if (text2.Contains(value2))
				{
					string value3 = string.Format(Config.Default.ServerCommandLineArgsIPMatchFormat, updateContext.LocalEndpoint.Address.ToString()).ToLower();
					if (!text2.Contains(value3))
					{
						continue;
					}
				}
				process.EnableRaisingEvents = true;
				if (process.HasExited)
				{
					return ServerProcessStatus.Stopped;
				}
				serverProcess = process;
				return ServerProcessStatus.Running;
			}
		}
		catch (Exception ex)
		{
			Logger.Error("GetServerProcessStatus. " + ex.Message + "\r\n" + ex.StackTrace);
		}
		return ServerProcessStatus.Stopped;
	}

	private static bool GetLocalNetworkStatus(IPEndPoint endpoint, out ServerInfo serverInfo, out int onlinePlayerCount)
	{
		serverInfo = null;
		onlinePlayerCount = 0;
		try
		{
			using (QueryMaster.Server server = ServerQuery.GetServerInstance(EngineType.Source, endpoint, false))
			{
				try
				{
					serverInfo = server?.GetInfo();
				}
				catch (Exception)
				{
					serverInfo = null;
				}
				try
				{
					onlinePlayerCount = (server?.GetPlayers()?.Where((Player p) => !string.IsNullOrWhiteSpace(p.Name?.Trim())))?.Count() ?? 0;
				}
				catch (Exception)
				{
					onlinePlayerCount = 0;
				}
			}
			return serverInfo != null;
		}
		catch (SocketException ex3)
		{
			Logger.Debug(string.Format("{0} - Failed checking local status for: {1}:{2}. {3}", "GetLocalNetworkStatus", endpoint.Address, endpoint.Port, ex3.Message));
		}
		catch (Exception ex4)
		{
			Logger.Debug(string.Format("{0} - Failed checking local status for: {1}:{2}. {3}", "GetLocalNetworkStatus", endpoint.Address, endpoint.Port, ex4.Message));
		}
		return false;
	}

	private static bool GetPublicNetworkStatusDirectly(IPEndPoint endpoint)
	{
		try
		{
			ServerInfo info;
			using (QueryMaster.Server server = ServerQuery.GetServerInstance(EngineType.Source, endpoint, false))
			{
				info = server.GetInfo();
			}
			return info != null;
		}
		catch (Exception ex)
		{
			Logger.Debug(string.Format("{0} - Failed checking public status for: {1}:{2}. {3}", "GetPublicNetworkStatusDirectly", endpoint.Address, endpoint.Port, ex.Message));
		}
		return false;
	}

	public static async Task<bool> GetPublicNetworkStatusViaAPIAsync(Uri uri, IPEndPoint endpoint)
	{
		try
		{
			string text;
			using (WebClient client = new WebClient())
			{
				text = await client.DownloadStringTaskAsync(uri);
			}
			if (text == null)
			{
				Logger.Debug($"Server info request returned null string for {endpoint.Address}:{endpoint.Port}");
				return false;
			}
			JObject jObject = JObject.Parse(text);
			if (jObject == null)
			{
				Logger.Debug($"Server info request failed to parse for {endpoint.Address}:{endpoint.Port} - '{text}'");
				return false;
			}
			JToken jToken = jObject.SelectToken("available");
			if (jToken == null)
			{
				Logger.Debug($"Server at {endpoint.Address}:{endpoint.Port} returned no availability.");
				return false;
			}
			return (bool)jToken;
		}
		catch (Exception ex)
		{
			Logger.Debug(string.Format("{0} - Failed checking public status for: {1}:{2}. {3}", "GetPublicNetworkStatusViaAPIAsync", endpoint.Address, endpoint.Port, ex.Message));
		}
		return false;
	}

	private void PostServerStatusUpdate(ServerStatusUpdateRegistration registration, ServerStatusUpdate statusUpdate)
	{
		_eventQueue.Post(delegate
		{
			if (_serverRegistrations.Contains(registration))
			{
				try
				{
					registration.UpdateCallback(registration, statusUpdate);
				}
				catch (Exception ex)
				{
					DebugUtils.WriteFormatThreadSafeAsync("Exception during server status update callback: {0}\n{1}", ex.Message, ex.StackTrace).DoNotWait();
				}
			}
			return TaskUtils.FinishedTask;
		});
	}
}
