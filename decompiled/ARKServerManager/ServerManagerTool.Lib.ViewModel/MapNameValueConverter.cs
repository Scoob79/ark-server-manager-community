using System;
using System.Globalization;
using System.Windows.Data;
using ServerManagerTool.Utils;
using WPFSharp.Globalizer;

namespace ServerManagerTool.Lib.ViewModel;

public class MapNameValueConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			if (!(value is string text))
			{
				return string.Empty;
			}
			string resourceString = GlobalizedApplication.Instance.GetResourceString("Map_" + text);
			if (!string.IsNullOrWhiteSpace(resourceString))
			{
				return resourceString;
			}
			string mapName = ModUtils.GetMapName(text);
			resourceString = GlobalizedApplication.Instance.GetResourceString("Map_" + mapName);
			if (!string.IsNullOrWhiteSpace(resourceString))
			{
				return resourceString;
			}
			if (!string.IsNullOrWhiteSpace(mapName))
			{
				return mapName;
			}
			return text;
		}
		catch
		{
			return value ?? string.Empty;
		}
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
