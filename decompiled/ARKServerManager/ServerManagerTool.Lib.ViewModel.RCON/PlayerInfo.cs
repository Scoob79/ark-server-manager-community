using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using ArkData;

namespace ServerManagerTool.Lib.ViewModel.RCON;

public class PlayerInfo : INotifyPropertyChanged
{
	private Dictionary<string, object> _properties = new Dictionary<string, object>();

	public string PlayerId
	{
		get
		{
			return Get<string>("PlayerId");
		}
		set
		{
			Set(value, "PlayerId");
		}
	}

	public string PlayerName
	{
		get
		{
			return Get<string>("PlayerName");
		}
		set
		{
			Set(value, "PlayerName");
			PlayerNameFilterString = value?.ToLower();
		}
	}

	public string PlayerNameFilterString { get; private set; }

	public long CharacterId
	{
		get
		{
			return Get<long>("CharacterId");
		}
		set
		{
			Set(value, "CharacterId");
		}
	}

	public string CharacterName
	{
		get
		{
			return Get<string>("CharacterName");
		}
		set
		{
			Set(value, "CharacterName");
			CharacterNameFilterString = value?.ToLower();
		}
	}

	public string CharacterNameFilterString { get; private set; }

	public bool IsOnline
	{
		get
		{
			return Get<bool>("IsOnline");
		}
		set
		{
			Set(value, "IsOnline");
		}
	}

	public bool IsAdmin
	{
		get
		{
			return Get<bool>("IsAdmin");
		}
		set
		{
			Set(value, "IsAdmin");
		}
	}

	public bool IsWhitelisted
	{
		get
		{
			return Get<bool>("IsWhitelisted");
		}
		set
		{
			Set(value, "IsWhitelisted");
		}
	}

	public string TribeName
	{
		get
		{
			return Get<string>("TribeName");
		}
		set
		{
			Set(value, "TribeName");
			TribeNameFilterString = value?.ToLower();
		}
	}

	public string TribeNameFilterString { get; private set; }

	public DateTime LastUpdated
	{
		get
		{
			return Get<DateTime>("LastUpdated");
		}
		set
		{
			Set(value, "LastUpdated");
		}
	}

	public bool IsValid
	{
		get
		{
			return Get<bool>("IsValid");
		}
		set
		{
			Set(value, "IsValid");
		}
	}

	public PlayerData PlayerData
	{
		get
		{
			return Get<PlayerData>("PlayerData");
		}
		set
		{
			Set(value, "PlayerData");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public PlayerInfo()
	{
		PlayerId = string.Empty;
		PlayerName = string.Empty;
		CharacterName = string.Empty;
		IsOnline = false;
		IsAdmin = false;
		IsWhitelisted = false;
		TribeName = string.Empty;
		LastUpdated = DateTime.MinValue;
		IsValid = true;
		PlayerData = null;
	}

	public void UpdateData(PlayerData playerData)
	{
		PlayerData = playerData;
		PlayerId = playerData?.PlayerId;
		CharacterId = playerData?.CharacterId ?? 0;
		CharacterName = playerData?.CharacterName;
		TribeName = playerData?.Tribe?.Name;
		LastUpdated = playerData?.FileUpdated ?? DateTime.MinValue;
	}

	public void UpdatePlatformData(PlayerData playerData)
	{
		if (playerData != null)
		{
			if (PlayerData?.PlayerName != null)
			{
				playerData.PlayerName = PlayerData.PlayerName;
			}
			playerData.LastPlatformUpdateUtc = PlayerData?.LastPlatformUpdateUtc ?? DateTime.MinValue;
			playerData.NoUpdateCount = PlayerData?.NoUpdateCount ?? 0;
		}
	}

	protected T Get<T>([CallerMemberName] string name = null)
	{
		object value = null;
		Dictionary<string, object> properties = _properties;
		if (properties != null && properties.TryGetValue(name, out value))
		{
			if (value != null)
			{
				return (T)value;
			}
			return default(T);
		}
		return default(T);
	}

	protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	protected void Set<T>(T value, [CallerMemberName] string name = null)
	{
		if (!object.Equals(value, Get<T>(name)))
		{
			if (_properties == null)
			{
				_properties = new Dictionary<string, object>();
			}
			_properties[name] = value;
			OnPropertyChanged(name);
		}
	}
}
