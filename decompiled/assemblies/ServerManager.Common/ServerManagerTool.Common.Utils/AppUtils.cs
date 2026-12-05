using System;
using System.Reflection;
using System.Xml;

namespace ServerManagerTool.Common.Utils;

public static class AppUtils
{
	public static string GetDeployedVersion()
	{
		try
		{
			return GetDeployedVersion(Assembly.GetEntryAssembly());
		}
		catch
		{
			return "Unknown";
		}
	}

	public static string GetDeployedVersion(Assembly assembly)
	{
		if (assembly == null)
		{
			return "Unknown";
		}
		try
		{
			string localPath = new Uri(assembly.GetName().CodeBase).LocalPath;
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(localPath + ".manifest");
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
			xmlNamespaceManager.AddNamespace("asmv1", "urn:schemas-microsoft-com:asm.v1");
			string xpath = "/asmv1:assembly/asmv1:assemblyIdentity/@version";
			return xmlDocument.SelectSingleNode(xpath, xmlNamespaceManager).Value;
		}
		catch
		{
			return "Unknown";
		}
	}
}
