using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using ArkData;
using NLog;
using QueryMaster;
using ServerManagerTool.Common.Enums;
using ServerManagerTool.Common.Extensions;
using ServerManagerTool.Common.Lib;
using ServerManagerTool.Common.Model;
using ServerManagerTool.Common.Utils;
using ServerManagerTool.Enums;
using ServerManagerTool.Lib.ViewModel.RCON;
using WPFSharp.Globalizer;

namespace ServerManagerTool.Lib;

public class ServerRcon : DependencyObject, IAsyncDisposable
{
	private const int STEAM_UPDATE_INTERVAL = 60;

	private const int PLAYER_LIST_INTERVAL = 5000;

	private const int GET_CHAT_INTERVAL = 1000;

	private const string NoResponseMatch = "Server received, But no response!!";

	public const string NoResponseOutput = "NO_RESPONSE";

	public const string RCON_COMMAND_LISTPLAYERS = "listplayers";

	public const string RCON_COMMAND_GETCHAT = "getchat";

	public const string RCON_COMMAND_SERVERCHAT = "serverchat";

	public const string RCON_COMMAND_WILDDINOWIPE = "DestroyWildDinos";

	public const string RCON_COMMAND_KICKPLAYER = "KickPlayer";

	public const string RCON_COMMAND_BANPLAYER = "BanPlayer";

	public const string RCON_COMMAND_UNBANPLAYER = "UnbanPlayer";

	public static readonly DependencyProperty StatusProperty = DependencyProperty.Register("Status", typeof(ConsoleStatus), typeof(ServerRcon), new PropertyMetadata(ConsoleStatus.Disconnected));

	public static readonly DependencyProperty PlayersProperty = DependencyProperty.Register("Players", typeof(SortableObservableCollection<ServerManagerTool.Lib.ViewModel.RCON.PlayerInfo>), typeof(ServerRcon), new PropertyMetadata(null));

	public static readonly DependencyProperty CountPlayersProperty = DependencyProperty.Register("CountPlayers", typeof(int), typeof(ServerRcon), new PropertyMetadata(0));

	public static readonly DependencyProperty CountInvalidPlayersProperty = DependencyProperty.Register("CountInvalidPlayers", typeof(int), typeof(ServerRcon), new PropertyMetadata(0));

	public static readonly DependencyProperty CountOnlinePlayersProperty = DependencyProperty.Register("CountOnlinePlayers", typeof(int), typeof(ServerRcon), new PropertyMetadata(0));

	private static readonly char[] lineSplitChars = new char[1] { '\n' };

	private static readonly char[] argsSplitChars = new char[1] { ' ' };

	private readonly ActionQueue _commandProcessor = new ActionQueue(TaskScheduler.Default);

	private readonly ActionQueue _outputProcessor = new ActionQueue(TaskScheduler.FromCurrentSynchronizationContext());

	private readonly List<CommandListener> _commandListeners = new List<CommandListener>();

	private readonly RCONParameters _rconParameters;

	private Rcon _console;

	private int _maxCommandRetries = 3;

	private readonly ConcurrentDictionary<string, ServerManagerTool.Lib.ViewModel.RCON.PlayerInfo> _players = new ConcurrentDictionary<string, ServerManagerTool.Lib.ViewModel.RCON.PlayerInfo>();

	private readonly object _updatePlayerCollectionLock = new object();

	private CancellationTokenSource _cancellationTokenSource;

	private readonly Logger _chatLogger;

	private readonly Logger _allLogger;

	private readonly Logger _eventLogger;

	private readonly Logger _debugLogger;

	private readonly Logger _errorLogger;

	private bool _disposed;

	public ConsoleStatus Status
	{
		get
		{
			return (ConsoleStatus)GetValue(StatusProperty);
		}
		set
		{
			SetValue(StatusProperty, value);
		}
	}

	public SortableObservableCollection<ServerManagerTool.Lib.ViewModel.RCON.PlayerInfo> Players
	{
		get
		{
			return (SortableObservableCollection<ServerManagerTool.Lib.ViewModel.RCON.PlayerInfo>)GetValue(PlayersProperty);
		}
		set
		{
			SetValue(PlayersProperty, value);
		}
	}

	public int CountPlayers
	{
		get
		{
			return (int)GetValue(CountPlayersProperty);
		}
		set
		{
			SetValue(CountPlayersProperty, value);
		}
	}

	public int CountInvalidPlayers
	{
		get
		{
			return (int)GetValue(CountInvalidPlayersProperty);
		}
		set
		{
			SetValue(CountInvalidPlayersProperty, value);
		}
	}

	public int CountOnlinePlayers
	{
		get
		{
			return (int)GetValue(CountOnlinePlayersProperty);
		}
		set
		{
			SetValue(CountOnlinePlayersProperty, value);
		}
	}

	public event EventHandler PlayersCollectionUpdated;

	public ServerRcon(RCONParameters parameters)
	{
		_rconParameters = parameters;
		_allLogger = App.GetProfileLogger(_rconParameters.ProfileId, "RCON_All", LogLevel.Info, LogLevel.Info);
		_chatLogger = App.GetProfileLogger(_rconParameters.ProfileId, "RCON_Chat", LogLevel.Info, LogLevel.Info);
		_eventLogger = App.GetProfileLogger(_rconParameters.ProfileId, "RCON_Event", LogLevel.Info, LogLevel.Info);
		_debugLogger = App.GetProfileLogger(_rconParameters.ProfileId, "RCON_Debug", LogLevel.Trace, LogLevel.Debug);
		_errorLogger = App.GetProfileLogger(_rconParameters.ProfileId, "RCON_Error", LogLevel.Error, LogLevel.Fatal);
		Players = new SortableObservableCollection<ServerManagerTool.Lib.ViewModel.RCON.PlayerInfo>();
	}

	public async ValueTask DisposeAsync()
	{
		if (_cancellationTokenSource != null)
		{
			_cancellationTokenSource.Cancel();
		}
		await _commandProcessor.DisposeAsync();
		await _outputProcessor.DisposeAsync();
		for (int num = _commandListeners.Count - 1; num >= 0; num--)
		{
			_commandListeners[num].Dispose();
		}
		_disposed = true;
	}

	public void Initialize()
	{
		_commandProcessor.PostAction((Func<Task>)AutoPlayerList);
		_commandProcessor.PostAction((Func<Task>)AutoGetChat);
		UpdatePlayersAsync().DoNotWait();
	}

	private void LogEvent(LogEventType eventType, string message)
	{
		switch (eventType)
		{
		case LogEventType.All:
			_allLogger?.Info(message);
			break;
		case LogEventType.Chat:
			_chatLogger?.Info(message);
			break;
		case LogEventType.Event:
			_eventLogger?.Info(message);
			break;
		}
	}

	internal void OnPlayerCollectionUpdated()
	{
		this.PlayersCollectionUpdated?.Invoke(this, EventArgs.Empty);
	}

	private bool Reconnect()
	{
		if (_console != null)
		{
			_console.Dispose();
			_console = null;
		}
		IPEndPoint endPoint = new IPEndPoint(_rconParameters.RCONHostIP, _rconParameters.RCONPort);
		QueryMaster.Server serverInstance = ServerQuery.GetServerInstance(EngineType.Source, endPoint, false);
		_console = serverInstance.GetControl(_rconParameters.RCONPassword);
		return _console != null;
	}

	public IDisposable RegisterCommandListener(Action<ConsoleCommand> callback)
	{
		CommandListener commandListener = new CommandListener
		{
			Callback = callback,
			DisposeAction = UnregisterCommandListener
		};
		_commandListeners.Add(commandListener);
		return commandListener;
	}

	private void UnregisterCommandListener(CommandListener listener)
	{
		_commandListeners.Remove(listener);
	}

	private Task AutoPlayerList()
	{
		return _commandProcessor.PostAction(delegate
		{
			ProcessInput(new ConsoleCommand
			{
				rawCommand = "listplayers",
				suppressCommand = true,
				suppressOutput = true
			});
			Task.Delay(5000).ContinueWith((Task t) => _commandProcessor.PostAction((Func<Task>)AutoPlayerList)).DoNotWait();
		});
	}

	private Task AutoGetChat()
	{
		return _commandProcessor.PostAction(delegate
		{
			ProcessInput(new ConsoleCommand
			{
				rawCommand = "getchat",
				suppressCommand = true,
				suppressOutput = true
			});
			Task.Delay(1000).ContinueWith((Task t) => _commandProcessor.PostAction((Func<Task>)AutoGetChat)).DoNotWait();
		});
	}

	public Task<bool> IssueCommand(string userCommand)
	{
		return _commandProcessor.PostAction(() => ProcessInput(new ConsoleCommand
		{
			rawCommand = userCommand
		}));
	}

	private bool ProcessInput(ConsoleCommand command)
	{
		try
		{
			if (!command.suppressCommand)
			{
				LogEvent(LogEventType.All, command.rawCommand);
			}
			string[] array = command.rawCommand.Split(argsSplitChars, 2);
			command.command = array[0];
			if (array.Length > 1)
			{
				command.args = array[1];
			}
			string text = SendCommand(command.rawCommand);
			if (text == null)
			{
				_debugLogger.Debug("SendCommand '" + command.rawCommand + "' do not return any results.");
			}
			else
			{
				string[] array2 = (from l in text.Split(lineSplitChars, StringSplitOptions.RemoveEmptyEntries)
					select l.Trim()).ToArray();
				if (!command.suppressOutput)
				{
					string[] array3 = array2;
					foreach (string message in array3)
					{
						LogEvent(LogEventType.All, message);
					}
				}
				if (array2.Length == 1 && array2[0].StartsWith("Server received, But no response!!"))
				{
					array2[0] = "NO_RESPONSE";
				}
				command.lines = array2;
			}
			command.status = ConsoleStatus.Connected;
			_outputProcessor.PostAction(delegate
			{
				ProcessOutput(command);
			});
			return true;
		}
		catch (Exception ex)
		{
			_errorLogger.Error("Failed to send command '" + command.rawCommand + "'. " + ex.Message);
			command.status = ConsoleStatus.Disconnected;
			_outputProcessor.PostAction(delegate
			{
				ProcessOutput(command);
			});
			return false;
		}
	}

	private void ProcessOutput(ConsoleCommand command)
	{
		HandleCommand(command);
		NotifyCommand(command);
	}

	private void HandleCommand(ConsoleCommand command)
	{
		Status = command.status;
		if (command.command.Equals("listplayers", StringComparison.OrdinalIgnoreCase))
		{
			command.lines = HandleListPlayersCommand(command.lines);
			command.suppressOutput = command.lines.Count() == 0;
		}
		if (command.command.Equals("getchat", StringComparison.OrdinalIgnoreCase))
		{
			IEnumerable<string> enumerable = command.lines.Where((string l) => !string.IsNullOrEmpty(l) && l != "NO_RESPONSE");
			if (enumerable.IsEmpty() && command.suppressCommand)
			{
				command.suppressOutput = true;
			}
			else
			{
				command.suppressOutput = false;
				command.lines = enumerable;
				foreach (string item in enumerable)
				{
					LogEvent(LogEventType.Chat, item);
					LogEvent(LogEventType.All, item);
				}
			}
		}
		if (command.command.Equals("serverchat", StringComparison.OrdinalIgnoreCase))
		{
			LogEvent(LogEventType.Chat, command.rawCommand);
			command.suppressOutput = true;
		}
		foreach (ComboBoxItem messageRconInputMode in GameData.GetMessageRconInputModes())
		{
			if (command.command.Equals(messageRconInputMode.ValueMember, StringComparison.OrdinalIgnoreCase))
			{
				LogEvent(LogEventType.Chat, command.rawCommand);
				command.suppressOutput = true;
			}
		}
	}

	private List<string> HandleListPlayersCommand(IEnumerable<string> commandLines)
	{
		Regex regex = new Regex("^(?<index>\\d*)\\. (?<playerName>.*), (?<playerId>\\d*)$");
		List<string> list = new List<string>();
		List<ServerManagerTool.Lib.ViewModel.RCON.PlayerInfo> onlinePlayers = new List<ServerManagerTool.Lib.ViewModel.RCON.PlayerInfo>();
		List<string> list2 = commandLines?.ToList() ?? new List<string>();
		if (list2.Count > 0)
		{
			foreach (string item in list2)
			{
				if (!regex.IsMatch(item))
				{
					continue;
				}
				Match match = regex.Match(item);
				string playerName = match.Groups["playerName"].Value.Trim();
				string playerId = match.Groups["playerId"].Value.Trim();
				if (onlinePlayers.FirstOrDefault((ServerManagerTool.Lib.ViewModel.RCON.PlayerInfo p) => p.PlayerId.Equals(playerId, StringComparison.OrdinalIgnoreCase)) != null)
				{
					continue;
				}
				ServerManagerTool.Lib.ViewModel.RCON.PlayerInfo newPlayer = new ServerManagerTool.Lib.ViewModel.RCON.PlayerInfo
				{
					PlayerId = playerId,
					PlayerName = playerName,
					IsOnline = true
				};
				onlinePlayers.Add(newPlayer);
				bool playerJoined = false;
				if (!string.IsNullOrWhiteSpace(newPlayer.PlayerName))
				{
					_players.AddOrUpdate(newPlayer.PlayerId, delegate
					{
						playerJoined = true;
						return newPlayer;
					}, delegate(string k, ServerManagerTool.Lib.ViewModel.RCON.PlayerInfo v)
					{
						playerJoined = !v.IsOnline;
						v.PlayerName = newPlayer.PlayerName;
						v.IsOnline = newPlayer.IsOnline;
						return v;
					});
				}
				if (playerJoined)
				{
					string text = string.Format(GlobalizedApplication.Instance.GetResourceString("Player_Join") ?? "'{0}' joined the game.", newPlayer.PlayerName);
					list.Add(text);
					LogEvent(LogEventType.Event, text);
					LogEvent(LogEventType.All, text);
				}
			}
		}
		foreach (ServerManagerTool.Lib.ViewModel.RCON.PlayerInfo item2 in _players.Values.Where((ServerManagerTool.Lib.ViewModel.RCON.PlayerInfo p) => onlinePlayers.FirstOrDefault((ServerManagerTool.Lib.ViewModel.RCON.PlayerInfo np) => np.PlayerId.Equals(p.PlayerId, StringComparison.OrdinalIgnoreCase)) == null))
		{
			if (item2.IsOnline)
			{
				item2.IsOnline = false;
				string text2 = string.Format(GlobalizedApplication.Instance.GetResourceString("Player_Leave") ?? "'{0}' left the game.", item2.PlayerName);
				list.Add(text2);
				LogEvent(LogEventType.Event, text2);
				LogEvent(LogEventType.All, text2);
			}
		}
		UpdatePlayerCollection();
		return list;
	}

	private void NotifyCommand(ConsoleCommand command)
	{
		foreach (CommandListener commandListener in _commandListeners)
		{
			try
			{
				commandListener.Callback(command);
			}
			catch (Exception ex)
			{
				_errorLogger.Error("Exception in command listener: {0}\n{1}", ex.Message, ex.StackTrace);
			}
		}
	}

	private string SendCommand(string command)
	{
		Exception ex = null;
		for (int i = 0; i < _maxCommandRetries; i++)
		{
			if (_console != null)
			{
				try
				{
					return _console.SendCommand(command);
				}
				catch (Exception ex2)
				{
					ex = ex2;
				}
				Task.Delay(100).Wait();
			}
			try
			{
				Reconnect();
			}
			catch (Exception ex3)
			{
				ex = ex3;
			}
		}
		_maxCommandRetries = 10;
		_errorLogger.Error($"Failed to connect to RCON at {_rconParameters.RCONHostIP}:{_rconParameters.RCONPort}. {ex.Message}");
		throw new Exception($"Command failed to send after {_maxCommandRetries} attempts.  Last exception: {ex.Message}", ex);
	}

	private async Task UpdatePlayersAsync()
	{
		if (_disposed)
		{
			return;
		}
		_cancellationTokenSource = new CancellationTokenSource();
		await UpdatePlayerDetailsAsync(_cancellationTokenSource.Token);
		bool cancelled = _cancellationTokenSource.IsCancellationRequested;
		if (!cancelled)
		{
			await TaskUtils.RunOnUIThreadAsync(delegate
			{
				UpdatePlayerCollection();
			});
		}
		_cancellationTokenSource.Dispose();
		_cancellationTokenSource = null;
		if (!cancelled)
		{
			await Task.Delay(5000).ContinueWith((Task t) => UpdatePlayersAsync());
		}
	}

	private async Task UpdatePlayerDetailsAsync(CancellationToken token)
	{
		if (_disposed || string.IsNullOrWhiteSpace(_rconParameters.InstallDirectory))
		{
			return;
		}
		DataContainer dataContainer = null;
		try
		{
			string profileSavePath = ServerProfile.GetProfileSavePath(_rconParameters.InstallDirectory, _rconParameters.AltSaveDirectoryName, _rconParameters.PGM_Enabled, _rconParameters.PGM_Name);
			dataContainer = await DataContainer.CreateAsync(profileSavePath, profileSavePath);
		}
		catch (Exception ex)
		{
			_errorLogger.Error("UpdatePlayerDetailsAsync - Error: CreateAsync. " + ex.Message + "\r\n" + ex.StackTrace);
			return;
		}
		if (token.IsCancellationRequested)
		{
			return;
		}
		await Task.Run(delegate
		{
			foreach (PlayerData player2 in dataContainer.Players)
			{
				string playerId = player2.PlayerId;
				if (!string.IsNullOrWhiteSpace(playerId))
				{
					_players.TryGetValue(playerId, out var value2);
					value2?.UpdatePlatformData(player2);
				}
			}
		}, token);
		try
		{
			await dataContainer.LoadSteamAsync(SteamUtils.SteamWebApiKey, 60);
		}
		catch (Exception ex2)
		{
			_errorLogger.Error("UpdatePlayerDetailsAsync - Error: LoadSteamAsync. " + ex2.Message + "\r\n" + ex2.StackTrace);
		}
		if (token.IsCancellationRequested)
		{
			return;
		}
		foreach (PlayerData playerData in dataContainer.Players)
		{
			if (token.IsCancellationRequested)
			{
				return;
			}
			await Task.Run(async delegate
			{
				string text = playerData.PlayerId;
				if (string.IsNullOrWhiteSpace(text))
				{
					text = Path.GetFileNameWithoutExtension(playerData.Filename);
					if (string.IsNullOrWhiteSpace(text))
					{
						_debugLogger.Debug("UpdatePlayerDetailsAsync - Error: corrupted profile.\r\n" + playerData.Filename + ".");
					}
					else
					{
						ServerManagerTool.Lib.ViewModel.RCON.PlayerInfo addValue = new ServerManagerTool.Lib.ViewModel.RCON.PlayerInfo
						{
							PlayerId = text,
							PlayerName = "< corrupted profile >",
							IsValid = false
						};
						_players.AddOrUpdate(text, addValue, delegate(string k, ServerManagerTool.Lib.ViewModel.RCON.PlayerInfo v)
						{
							v.PlayerName = "< corrupted profile >";
							v.IsValid = false;
							return v;
						});
					}
				}
				else
				{
					ServerManagerTool.Lib.ViewModel.RCON.PlayerInfo addValue2 = new ServerManagerTool.Lib.ViewModel.RCON.PlayerInfo
					{
						PlayerId = text,
						PlayerName = playerData.PlayerName,
						IsValid = true
					};
					_players.AddOrUpdate(text, addValue2, delegate(string k, ServerManagerTool.Lib.ViewModel.RCON.PlayerInfo v)
					{
						v.PlayerName = playerData.PlayerName;
						v.IsValid = true;
						return v;
					});
				}
				if (_players.TryGetValue(text, out var player) && player != null)
				{
					player.UpdateData(playerData);
					await TaskUtils.RunOnUIThreadAsync(delegate
					{
						player.IsAdmin = _rconParameters?.Server?.Profile?.ServerFilesAdmins?.Any((PlayerUserItem u) => u.PlayerId.Equals(player.PlayerId, StringComparison.OrdinalIgnoreCase)) == true;
						player.IsWhitelisted = _rconParameters?.Server?.Profile?.ServerFilesWhitelisted?.Any((PlayerUserItem u) => u.PlayerId.Equals(player.PlayerId, StringComparison.OrdinalIgnoreCase)) == true;
					});
				}
			}, token);
		}
		if (token.IsCancellationRequested)
		{
			return;
		}
		ServerManagerTool.Lib.ViewModel.RCON.PlayerInfo[] array = _players.Values.Where((ServerManagerTool.Lib.ViewModel.RCON.PlayerInfo p) => dataContainer.Players.FirstOrDefault((PlayerData pd) => pd.PlayerId.Equals(p.PlayerId, StringComparison.OrdinalIgnoreCase)) == null).ToArray();
		foreach (ServerManagerTool.Lib.ViewModel.RCON.PlayerInfo playerInfo in array)
		{
			_players.TryRemove(playerInfo.PlayerId, out var _);
		}
	}

	private void UpdatePlayerCollection()
	{
		lock (_updatePlayerCollectionLock)
		{
			Players = new SortableObservableCollection<ServerManagerTool.Lib.ViewModel.RCON.PlayerInfo>(_players.Values);
			CountPlayers = Players.Count;
			CountInvalidPlayers = Players.Count((ServerManagerTool.Lib.ViewModel.RCON.PlayerInfo p) => !p.IsValid);
			CountOnlinePlayers = Players.Count((ServerManagerTool.Lib.ViewModel.RCON.PlayerInfo p) => p.IsOnline);
			OnPlayerCollectionUpdated();
		}
	}
}
