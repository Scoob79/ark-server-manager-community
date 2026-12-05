using System;
using System.Globalization;
using System.Windows.Data;

namespace ServerManagerTool.Lib.ViewModel;

public class PrimalItemClassNameToDisplayNameConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return Convert(value);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}

	public static object Convert(object value)
	{
		try
		{
			string text = value as string;
			string text2 = GameData.FriendlyNameForClass(text);
			if (!string.IsNullOrWhiteSpace(text2) && !text2.Equals(text))
			{
				return text2;
			}
			int num = text.IndexOf('_');
			int num2 = text.LastIndexOf('_');
			return text.Substring(num + 1, num2 - num - 1).Replace('_', ' ');
		}
		catch
		{
			return value;
		}
	}
}
