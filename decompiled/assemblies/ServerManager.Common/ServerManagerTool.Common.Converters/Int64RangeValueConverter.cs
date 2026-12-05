using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Markup;

namespace ServerManagerTool.Common.Converters;

public class Int64RangeValueConverter : MarkupExtension, IValueConverter
{
	public const string DEFAULT_CULTURE_CODE = "en-US";

	protected long MinValue { get; set; }

	protected long MaxValue { get; set; }

	public Int64RangeValueConverter()
	{
		MinValue = long.MinValue;
		MaxValue = long.MaxValue;
	}

	public Int64RangeValueConverter(long minValue)
	{
		MinValue = minValue;
		MaxValue = long.MaxValue;
	}

	public Int64RangeValueConverter(long minValue, long maxValue)
	{
		MinValue = minValue;
		MaxValue = maxValue;
	}

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		long val = System.Convert.ToInt64(value);
		val = Math.Max(MinValue, val);
		val = Math.Min(MaxValue, val);
		return val;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null || value.ToString() == string.Empty)
		{
			return null;
		}
		if (!long.TryParse(value.ToString(), NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.GetCultureInfo("en-US"), out var result))
		{
			return null;
		}
		result = Math.Max(MinValue, result);
		result = Math.Min(MaxValue, result);
		return result;
	}

	public override object ProvideValue(IServiceProvider serviceProvider)
	{
		return this;
	}
}
