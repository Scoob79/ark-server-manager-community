using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.Serialization;

namespace ServerManagerTool.Common.Model;

[DataContract]
public class PlayerUserList : ObservableCollection<PlayerUserItem>
{
	public void AddRange(PlayerUserList list)
	{
		if (list == null)
		{
			return;
		}
		foreach (PlayerUserItem item in list)
		{
			if (!string.IsNullOrWhiteSpace(item?.PlayerId) && !this.Any((PlayerUserItem i) => i.PlayerId.Equals(item.PlayerId)))
			{
				Add(item);
			}
		}
	}

	public static PlayerUserList GetList(SteamUserDetailResponse response, IEnumerable<string> ids)
	{
		if (ids == null)
		{
			return new PlayerUserList();
		}
		PlayerUserList playerUserList = new PlayerUserList();
		foreach (string id in ids)
		{
			playerUserList.Add(new PlayerUserItem
			{
				PlayerId = id,
				PlayerName = "<not available>"
			});
		}
		if (response?.players != null)
		{
			foreach (SteamUserDetail detail in response.players)
			{
				PlayerUserItem playerUserItem = playerUserList.FirstOrDefault((PlayerUserItem i) => i.PlayerId == detail.steamid);
				if (playerUserItem != null)
				{
					playerUserItem.PlayerId = detail.steamid;
					playerUserItem.PlayerName = detail.personaname ?? string.Empty;
				}
			}
		}
		for (int num = playerUserList.Count - 1; num >= 0; num--)
		{
			if (playerUserList[num] == null)
			{
				playerUserList.RemoveAt(num);
			}
		}
		return playerUserList;
	}

	public void Remove(string steamId)
	{
		PlayerUserItem[] array = this.Where((PlayerUserItem i) => i.PlayerId.Equals(steamId, StringComparison.OrdinalIgnoreCase)).ToArray();
		foreach (PlayerUserItem item in array)
		{
			Remove(item);
		}
	}

	public IEnumerable<string> ToEnumerable()
	{
		return this.Select((PlayerUserItem i) => i.PlayerId);
	}

	public string ToDelimitedString(string delimiter)
	{
		return string.Join(delimiter, this.Select((PlayerUserItem i) => i.PlayerId));
	}

	public override string ToString()
	{
		return string.Format("{0} - {1}", "PlayerUserList", base.Count);
	}
}
