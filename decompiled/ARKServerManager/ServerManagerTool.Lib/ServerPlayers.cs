using System;
using System.Collections.Concurrent;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using ArkData;
using NLog;
using ServerManagerTool.Common.Model;
using ServerManagerTool.Common.Utils;
using ServerManagerTool.Enums;
using ServerManagerTool.Lib.ViewModel.RCON;

namespace ServerManagerTool.Lib;

public class ServerPlayers : DependencyObject
{
	private const int PLAYER_LIST_INTERVAL = 5000;

	private const int STEAM_UPDATE_INTERVAL = 60;

	public static readonly DependencyProperty PlayersProperty = DependencyProperty.Register("Players", typeof(SortableObservableCollection<PlayerInfo>), typeof(ServerPlayers), new PropertyMetadata(null));

	public static readonly DependencyProperty CountPlayersProperty = DependencyProperty.Register("CountPlayers", typeof(int), typeof(ServerPlayers), new PropertyMetadata(0));

	public static readonly DependencyProperty CountInvalidPlayersProperty = DependencyProperty.Register("CountInvalidPlayers", typeof(int), typeof(ServerPlayers), new PropertyMetadata(0));

	private readonly ConcurrentDictionary<string, PlayerInfo> _players = new ConcurrentDictionary<string, PlayerInfo>();

	private readonly object _updatePlayerCollectionLock = new object();

	private CancellationTokenSource _cancellationTokenSource;

	private PlayerListParameters _playerListParameters;

	private Logger _allLogger;

	private Logger _eventLogger;

	private Logger _debugLogger;

	private Logger _errorLogger;

	private bool _disposed;

	public SortableObservableCollection<PlayerInfo> Players
	{
		get
		{
			return (SortableObservableCollection<PlayerInfo>)GetValue(PlayersProperty);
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

	public event EventHandler PlayersCollectionUpdated;

	public ServerPlayers(PlayerListParameters parameters)
	{
		Players = new SortableObservableCollection<PlayerInfo>();
		_playerListParameters = parameters;
		_allLogger = App.GetProfileLogger(_playerListParameters.ProfileId, "PlayerList_All", LogLevel.Info, LogLevel.Info);
		_eventLogger = App.GetProfileLogger(_playerListParameters.ProfileId, "PlayerList_Event", LogLevel.Info, LogLevel.Info);
		_debugLogger = App.GetProfileLogger(_playerListParameters.ProfileId, "PlayerList_Debug", LogLevel.Trace, LogLevel.Debug);
		_errorLogger = App.GetProfileLogger(_playerListParameters.ProfileId, "PlayerList_Error", LogLevel.Error, LogLevel.Fatal);
		UpdatePlayersAsync().DoNotWait();
	}

	public void Dispose()
	{
		if (_cancellationTokenSource != null)
		{
			_cancellationTokenSource.Cancel();
		}
		_disposed = true;
	}

	private void LogEvent(LogEventType eventType, string message)
	{
		switch (eventType)
		{
		case LogEventType.All:
			_allLogger?.Info(message);
			break;
		case LogEventType.Event:
			_eventLogger?.Info(message);
			break;
		}
	}

	protected void OnPlayerCollectionUpdated()
	{
		this.PlayersCollectionUpdated?.Invoke(this, EventArgs.Empty);
	}

	private async Task UpdatePlayersAsync()
	{
		if (_disposed)
		{
			return;
		}
		_cancellationTokenSource = new CancellationTokenSource();
		_ = _cancellationTokenSource.Token;
		await UpdatePlayerDetailsAsync(_cancellationTokenSource.Token).ContinueWith((Func<Task, Task>)async delegate
		{
			await TaskUtils.RunOnUIThreadAsync(delegate
			{
				UpdatePlayerCollection();
			});
		}, TaskContinuationOptions.NotOnCanceled).ContinueWith(delegate
		{
			bool isCancellationRequested = _cancellationTokenSource.IsCancellationRequested;
			_cancellationTokenSource.Dispose();
			_cancellationTokenSource = null;
			if (!isCancellationRequested)
			{
				Task.Delay(5000).ContinueWith((Task task) => UpdatePlayersAsync());
			}
		});
	}

	private async Task UpdatePlayerDetailsAsync(CancellationToken token)
	{
		if (string.IsNullOrWhiteSpace(_playerListParameters.InstallDirectory))
		{
			return;
		}
		string profileSavePath = ServerProfile.GetProfileSavePath(_playerListParameters.InstallDirectory, _playerListParameters.AltSaveDirectoryName, _playerListParameters.PGM_Enabled, _playerListParameters.PGM_Name);
		DataContainer dataContainer = null;
		_ = DateTime.MinValue;
		try
		{
			dataContainer = await DataContainer.CreateAsync(profileSavePath, profileSavePath);
		}
		catch (Exception ex)
		{
			_errorLogger?.Error("UpdatePlayerDetailsAsync - Error: CreateAsync. " + ex.Message + "\r\n" + ex.StackTrace);
			return;
		}
		token.ThrowIfCancellationRequested();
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
			_errorLogger?.Error("UpdatePlayerDetailsAsync - Error: LoadSteamAsync. " + ex2.Message + "\r\n" + ex2.StackTrace);
		}
		token.ThrowIfCancellationRequested();
		_ = dataContainer.Players.Count;
		foreach (PlayerData playerData in dataContainer.Players)
		{
			token.ThrowIfCancellationRequested();
			await Task.Run(async delegate
			{
				string text = playerData.PlayerId;
				if (!string.IsNullOrWhiteSpace(text))
				{
					PlayerInfo addValue = new PlayerInfo
					{
						PlayerId = playerData.PlayerId,
						PlayerName = playerData.PlayerName,
						IsValid = true
					};
					_players.AddOrUpdate(text, addValue, delegate(string k, PlayerInfo v)
					{
						v.PlayerName = playerData.PlayerName;
						v.IsValid = true;
						return v;
					});
				}
				else
				{
					text = Path.GetFileNameWithoutExtension(playerData.Filename);
					if (!string.IsNullOrWhiteSpace(text))
					{
						PlayerInfo addValue2 = new PlayerInfo
						{
							PlayerId = text,
							PlayerName = "< corrupted profile >",
							IsValid = false
						};
						_players.AddOrUpdate(text, addValue2, delegate(string k, PlayerInfo v)
						{
							v.PlayerName = "< corrupted profile >";
							v.IsValid = false;
							return v;
						});
					}
					else
					{
						_debugLogger?.Debug("UpdatePlayerDetailsAsync - Error: corrupted profile.\r\n" + playerData.Filename + ".");
					}
				}
				if (_players.TryGetValue(text, out var player) && player != null)
				{
					player.UpdateData(playerData);
					await TaskUtils.RunOnUIThreadAsync(delegate
					{
						player.IsAdmin = _playerListParameters?.Server?.Profile?.ServerFilesAdmins?.Any((PlayerUserItem u) => u.PlayerId.Equals(player.PlayerId, StringComparison.OrdinalIgnoreCase)) == true;
						player.IsWhitelisted = _playerListParameters?.Server?.Profile?.ServerFilesWhitelisted?.Any((PlayerUserItem u) => u.PlayerId.Equals(player.PlayerId, StringComparison.OrdinalIgnoreCase)) == true;
					});
				}
			}, token);
		}
		token.ThrowIfCancellationRequested();
		PlayerInfo[] array = _players.Values.Where((PlayerInfo p) => dataContainer.Players.FirstOrDefault((PlayerData pd) => pd.PlayerId.Equals(p.PlayerId, StringComparison.OrdinalIgnoreCase)) == null).ToArray();
		foreach (PlayerInfo playerInfo in array)
		{
			_players.TryRemove(playerInfo.PlayerId, out var _);
		}
	}

	private void UpdatePlayerCollection()
	{
		lock (_updatePlayerCollectionLock)
		{
			Players = new SortableObservableCollection<PlayerInfo>(_players.Values);
			CountPlayers = Players.Count;
			CountInvalidPlayers = Players.Count((PlayerInfo p) => !p.IsValid);
			OnPlayerCollectionUpdated();
		}
	}
}
