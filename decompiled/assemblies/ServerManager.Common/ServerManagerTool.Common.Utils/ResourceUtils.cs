using System;
using System.Windows;

namespace ServerManagerTool.Common.Utils;

public static class ResourceUtils
{
	public static string GetResourceString(ResourceDictionary resources, string inKey)
	{
		if (resources == null)
		{
			throw new ArgumentNullException("resources", "parameter cannot be null.");
		}
		if (string.IsNullOrWhiteSpace(inKey))
		{
			throw new ArgumentNullException("inKey", "parameter cannot be null.");
		}
		if (resources.Contains(inKey) && resources[inKey] is string)
		{
			return resources[inKey].ToString().Replace("\\r", "\r").Replace("\\n", "\n");
		}
		return null;
	}
}
