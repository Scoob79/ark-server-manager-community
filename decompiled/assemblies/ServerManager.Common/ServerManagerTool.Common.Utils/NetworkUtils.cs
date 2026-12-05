using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Threading.Tasks;
using NLog;
using ServerManagerTool.Common.Lib;

namespace ServerManagerTool.Common.Utils;

public static class NetworkUtils
{
	private static readonly Logger _logger = LogManager.GetCurrentClassLogger();

	public static List<NetworkAdapterEntry> GetAvailableIPV4NetworkAdapters()
	{
		List<NetworkAdapterEntry> list = new List<NetworkAdapterEntry>();
		NetworkInterface[] allNetworkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
		foreach (NetworkInterface ifc in allNetworkInterfaces)
		{
			IPInterfaceProperties iPProperties = ifc.GetIPProperties();
			if (iPProperties != null)
			{
				list.AddRange(from a in iPProperties.UnicastAddresses
					select a.Address into a
					where a.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(a)
					select new NetworkAdapterEntry(a, ifc.Description));
			}
		}
		return list;
	}

	public static async Task<Version> GetLatestServerManagerVersion(string url)
	{
		using WebClient webClient = new WebClient();
		try
		{
			return Version.Parse(await webClient.DownloadStringTaskAsync(url));
		}
		catch (Exception ex)
		{
			_logger.Error("GetLatestServerManagerVersion - Exception checking for Server Manager version. " + ex.Message);
			return new Version();
		}
	}

	public static NetworkAdapterEntry GetPreferredIP(IEnumerable<NetworkAdapterEntry> adapters)
	{
		NetworkAdapterEntry networkAdapterEntry = adapters.FirstOrDefault((NetworkAdapterEntry a) => a.IPAddress.StartsWith("192.168."));
		if (networkAdapterEntry == null)
		{
			networkAdapterEntry = adapters.FirstOrDefault((NetworkAdapterEntry a) => a.IPAddress.StartsWith("10.0."));
			if (networkAdapterEntry == null)
			{
				networkAdapterEntry = adapters.FirstOrDefault();
			}
		}
		return networkAdapterEntry;
	}

	public static string DiscoverPublicIP()
	{
		using WebClient webClient = new WebClient();
		try
		{
			string text = webClient.DownloadString(CommonConfig.Default.PublicIPCheckUrl1);
			if (IPAddress.TryParse(text, out var _))
			{
				return text;
			}
			text = webClient.DownloadString(CommonConfig.Default.PublicIPCheckUrl2);
			if (IPAddress.TryParse(text, out var _))
			{
				return text;
			}
		}
		catch (Exception ex)
		{
			_logger.Error("DiscoverPublicIP - Exception checking for public ip. " + ex.Message);
		}
		return string.Empty;
	}

	public static async Task<string> DiscoverPublicIPAsync()
	{
		using WebClient webClient = new WebClient();
		_ = 1;
		try
		{
			string text = await webClient.DownloadStringTaskAsync(CommonConfig.Default.PublicIPCheckUrl1);
			if (IPAddress.TryParse(text, out var _))
			{
				return text;
			}
			text = await webClient.DownloadStringTaskAsync(CommonConfig.Default.PublicIPCheckUrl2);
			if (IPAddress.TryParse(text, out var _))
			{
				return text;
			}
		}
		catch (Exception ex)
		{
			_logger.Error("DiscoverPublicIPAsync - Exception checking for public ip. " + ex.Message);
		}
		return string.Empty;
	}

	public static async Task PerformCallToAPIAsync(Uri uri)
	{
		try
		{
			using WebClient client = new WebClient();
			string text = await client.DownloadStringTaskAsync(uri);
			_logger.Debug("PerformCallToAPIAsync - Response calling API: " + text);
		}
		catch (Exception ex)
		{
			_logger.Debug("PerformCallToAPIAsync - Failed calling API.\r\n" + ex.Message);
		}
	}
}
