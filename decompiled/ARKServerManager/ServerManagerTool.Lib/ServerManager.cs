using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Windows;
using ServerManagerTool.Common.Model;
using ServerManagerTool.Common.Utils;

namespace ServerManagerTool.Lib;

public class ServerManager : DependencyObject
{
	public static readonly DependencyProperty ServersProperty;

	public static ServerManager Instance { get; private set; }

	public SortableObservableCollection<Server> Servers
	{
		get
		{
			return (SortableObservableCollection<Server>)GetValue(ServersProperty);
		}
		set
		{
			SetValue(ServersProperty, value);
		}
	}

	static ServerManager()
	{
		ServersProperty = DependencyProperty.Register("Servers", typeof(SortableObservableCollection<Server>), typeof(ServerManager), new PropertyMetadata(new SortableObservableCollection<Server>()));
		Instance = new ServerManager();
	}

	public ServerManager()
	{
		Servers.CollectionChanged += Servers_CollectionChanged;
	}

	private void Servers_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.Action != NotifyCollectionChangedAction.Remove)
		{
			return;
		}
		foreach (Server oldItem in e.OldItems)
		{
			oldItem.Dispose();
		}
	}

	public int AddFromPath(string path)
	{
		Server server = Server.FromPath(path);
		if (server == null)
		{
			return Servers.Count - 1;
		}
		Servers.Add(server);
		return Servers.Count - 1;
	}

	public int AddNew()
	{
		Server server = Server.FromDefaults();
		if (server == null)
		{
			return Servers.Count - 1;
		}
		Servers.Add(server);
		return Servers.Count - 1;
	}

	public void Remove(Server server, bool deleteProfile)
	{
		if (server == null)
		{
			return;
		}
		if (server.Profile != null)
		{
			server.Profile.Save(updateFolderPermissions: false, updateSchedules: false, null);
		}
		if (deleteProfile)
		{
			string text = server.Profile?.GetProfileFile();
			if (!string.IsNullOrWhiteSpace(text) && File.Exists(text))
			{
				SecurityUtils.SetFileOwnershipForAllUsers(text);
				try
				{
					File.Delete(text);
				}
				catch (Exception)
				{
				}
			}
			string text2 = server.Profile?.GetProfileConfigDir_Old();
			if (!string.IsNullOrWhiteSpace(text2) && Directory.Exists(text2))
			{
				SecurityUtils.SetDirectoryOwnershipForAllUsers(text2);
				try
				{
					Directory.Delete(text2, recursive: true);
				}
				catch (Exception)
				{
				}
			}
		}
		server.Runtime?.DeleteFirewallRules();
		server.Dispose();
		Servers.Remove(server);
	}

	public void CheckProfiles()
	{
		Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
		foreach (Server server in Servers)
		{
			if (server != null && server.Profile != null)
			{
				while (dictionary.ContainsKey(server.Profile.ProfileID))
				{
					server.Profile.ResetProfileId();
				}
				dictionary.Add(server.Profile.ProfileID, value: true);
			}
		}
	}

	public void SortServers()
	{
		Servers.Sort((Server s) => s.Profile?.SortKey);
	}
}
