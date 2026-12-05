using System;
using System.Globalization;
using System.Numerics;
using System.Windows.Data;
using ServerManagerTool.Common.Utils;

namespace ServerManagerTool.Common.Converters;

public class ProcessorAffinityConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!BigInteger.TryParse(value.ToString(), out var result))
		{
			return "Invalid";
		}
		if (!ProcessUtils.IsProcessorAffinityValid(result))
		{
			return "Invalid";
		}
		if (result == BigInteger.Zero)
		{
			return "All";
		}
		string text = string.Empty;
		string arg = string.Empty;
		int num = 0;
		while (true)
		{
			BigInteger bigInteger = (BigInteger)Math.Pow(2.0, num);
			if (bigInteger > result)
			{
				break;
			}
			if ((result & bigInteger) == bigInteger)
			{
				text = $"{text}{arg}{num}";
				arg = ", ";
			}
			num++;
		}
		return text;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new InvalidOperationException("ProcessorAffinityConverter can only be used OneWay.");
	}
}
