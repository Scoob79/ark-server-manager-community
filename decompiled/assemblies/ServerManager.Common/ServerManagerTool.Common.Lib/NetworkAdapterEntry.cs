using System.Net;

namespace ServerManagerTool.Common.Lib;

public class NetworkAdapterEntry
{
	public string IPAddress { get; set; }

	public string Description { get; set; }

	public NetworkAdapterEntry(IPAddress address, string description)
	{
		IPAddress = address.ToString();
		Description = description;
	}

	public NetworkAdapterEntry(string address, string description)
	{
		IPAddress = address;
		Description = description;
	}
}
