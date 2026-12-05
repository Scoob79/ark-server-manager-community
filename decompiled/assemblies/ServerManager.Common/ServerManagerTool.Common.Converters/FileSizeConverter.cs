using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Markup;

namespace ServerManagerTool.Common.Converters;

public class FileSizeConverter : MarkupExtension, IValueConverter
{
	private const decimal DIVISOR = 1024m;

	private static readonly string[] suffixes = new string[6] { "Bytes", "KB", "MB", "GB", "TB", "PB" };

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		int num = 0;
		decimal num2 = System.Convert.ToDecimal(value);
		while (num2 / 1024m >= 1m)
		{
			num2 /= 1024m;
			num++;
		}
		return $"{num2:n2} {suffixes[num]}";
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new InvalidOperationException("FileSizeConverter can only be used OneWay.");
	}

	public override object ProvideValue(IServiceProvider serviceProvider)
	{
		return this;
	}
}
