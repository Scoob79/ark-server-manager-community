using System;
using System.IO;
using System.Reflection;

namespace ServerManagerTool.Common.Utils;

public static class AssemblyUtils
{
	public static string GetAttributePropertyValue(Assembly assembly, Type attributeType, string propertyName)
	{
		Attribute[] array = (Attribute[])assembly.GetCustomAttributes(attributeType, inherit: true);
		if (array.Length != 0)
		{
			PropertyInfo property = attributeType.GetProperty(propertyName, typeof(string));
			if (property != null)
			{
				return (string)property.GetValue(array[0], null);
			}
		}
		return "?";
	}

	public static string GetBuildDate()
	{
		return GetBuildDate(Assembly.GetEntryAssembly());
	}

	public static string GetBuildDate(Assembly assembly)
	{
		if (assembly != null && assembly.Location != null)
		{
			return File.GetLastWriteTime(assembly.Location).ToString();
		}
		return string.Empty;
	}

	public static string GetCompanyName()
	{
		return GetCompanyName(Assembly.GetEntryAssembly());
	}

	public static string GetCompanyName(Assembly assembly)
	{
		object[] customAttributes = assembly.GetCustomAttributes(typeof(AssemblyCompanyAttribute), inherit: false);
		if (customAttributes.Length != 0)
		{
			AssemblyCompanyAttribute assemblyCompanyAttribute = (AssemblyCompanyAttribute)customAttributes[0];
			if (!string.IsNullOrWhiteSpace(assemblyCompanyAttribute.Company))
			{
				return assemblyCompanyAttribute.Company;
			}
		}
		return string.Empty;
	}

	public static string GetCopyrightText()
	{
		return GetCopyrightText(Assembly.GetEntryAssembly());
	}

	public static string GetCopyrightText(Assembly assembly)
	{
		object[] customAttributes = assembly.GetCustomAttributes(typeof(AssemblyCopyrightAttribute), inherit: false);
		if (customAttributes.Length != 0)
		{
			AssemblyCopyrightAttribute assemblyCopyrightAttribute = (AssemblyCopyrightAttribute)customAttributes[0];
			if (!string.IsNullOrWhiteSpace(assemblyCopyrightAttribute.Copyright))
			{
				return assemblyCopyrightAttribute.Copyright;
			}
		}
		return string.Empty;
	}

	public static string GetDescription()
	{
		return GetDescription(Assembly.GetEntryAssembly());
	}

	public static string GetDescription(Assembly assembly)
	{
		object[] customAttributes = assembly.GetCustomAttributes(typeof(AssemblyDescriptionAttribute), inherit: false);
		if (customAttributes.Length != 0)
		{
			AssemblyDescriptionAttribute assemblyDescriptionAttribute = (AssemblyDescriptionAttribute)customAttributes[0];
			if (!string.IsNullOrWhiteSpace(assemblyDescriptionAttribute.Description))
			{
				return assemblyDescriptionAttribute.Description;
			}
		}
		return string.Empty;
	}

	public static string GetFileVersion()
	{
		return GetFileVersion(Assembly.GetEntryAssembly());
	}

	public static string GetFileVersion(Assembly assembly)
	{
		object[] customAttributes = assembly.GetCustomAttributes(typeof(AssemblyFileVersionAttribute), inherit: false);
		if (customAttributes.Length != 0)
		{
			AssemblyFileVersionAttribute assemblyFileVersionAttribute = (AssemblyFileVersionAttribute)customAttributes[0];
			if (!string.IsNullOrWhiteSpace(assemblyFileVersionAttribute.Version))
			{
				return assemblyFileVersionAttribute.Version;
			}
		}
		return string.Empty;
	}

	public static string GetProductName()
	{
		return GetProductName(Assembly.GetEntryAssembly());
	}

	public static string GetProductName(Assembly assembly)
	{
		object[] customAttributes = assembly.GetCustomAttributes(typeof(AssemblyProductAttribute), inherit: false);
		if (customAttributes.Length != 0)
		{
			AssemblyProductAttribute assemblyProductAttribute = (AssemblyProductAttribute)customAttributes[0];
			if (!string.IsNullOrWhiteSpace(assemblyProductAttribute.Product))
			{
				return assemblyProductAttribute.Product;
			}
		}
		return string.Empty;
	}

	public static string GetTitle()
	{
		return GetTitle(Assembly.GetEntryAssembly());
	}

	public static string GetTitle(Assembly assembly)
	{
		object[] customAttributes = assembly.GetCustomAttributes(typeof(AssemblyTitleAttribute), inherit: false);
		if (customAttributes.Length != 0)
		{
			AssemblyTitleAttribute assemblyTitleAttribute = (AssemblyTitleAttribute)customAttributes[0];
			if (!string.IsNullOrWhiteSpace(assemblyTitleAttribute.Title))
			{
				return assemblyTitleAttribute.Title;
			}
		}
		return Path.GetFileNameWithoutExtension(Assembly.GetExecutingAssembly().CodeBase);
	}

	public static string GetTrademark()
	{
		return GetTrademark(Assembly.GetEntryAssembly());
	}

	public static string GetTrademark(Assembly assembly)
	{
		object[] customAttributes = assembly.GetCustomAttributes(typeof(AssemblyTrademarkAttribute), inherit: false);
		if (customAttributes.Length != 0)
		{
			AssemblyTrademarkAttribute assemblyTrademarkAttribute = (AssemblyTrademarkAttribute)customAttributes[0];
			if (!string.IsNullOrWhiteSpace(assemblyTrademarkAttribute.Trademark))
			{
				return assemblyTrademarkAttribute.Trademark;
			}
		}
		return string.Empty;
	}

	public static string GetVersion()
	{
		return GetVersion(Assembly.GetEntryAssembly());
	}

	public static string GetVersion(Assembly assembly)
	{
		return assembly.GetName().Version.ToString();
	}
}
