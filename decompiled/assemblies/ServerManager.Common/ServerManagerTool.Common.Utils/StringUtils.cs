using System;
using System.Globalization;
using System.Reflection;
using ServerManagerTool.Common.Attibutes;
using ServerManagerTool.Common.Model;

namespace ServerManagerTool.Common.Utils;

public static class StringUtils
{
	public const string DEFAULT_CULTURE_CODE = "en-US";

	public static string GetPropertyValue(object value, PropertyInfo property, bool quotedString = true)
	{
		if (property.PropertyType == typeof(float))
		{
			return ((float)value).ToString("0.000000####", CultureInfo.GetCultureInfo("en-US"));
		}
		if (property.PropertyType == typeof(string))
		{
			if (quotedString)
			{
				return $"\"{value}\"";
			}
			return $"{value}";
		}
		return Convert.ToString(value, CultureInfo.GetCultureInfo("en-US"));
	}

	public static string GetPropertyValue(object value, PropertyInfo property, BaseIniFileEntryAttribute attribute)
	{
		if (property.PropertyType == typeof(int) || property.PropertyType == typeof(NullableValue<int>))
		{
			return Convert.ToString(value, CultureInfo.GetCultureInfo("en-US"));
		}
		if (property.PropertyType == typeof(long) || property.PropertyType == typeof(NullableValue<long>))
		{
			return Convert.ToString(value, CultureInfo.GetCultureInfo("en-US"));
		}
		if (property.PropertyType == typeof(float) || property.PropertyType == typeof(NullableValue<float>))
		{
			return ((float)value).ToString("0.000000####", CultureInfo.GetCultureInfo("en-US"));
		}
		if (property.PropertyType == typeof(bool))
		{
			bool flag = (bool)value;
			if (attribute.InvertBoolean)
			{
				flag = !flag;
			}
			if (attribute.WriteBooleanAsInteger)
			{
				return flag ? "1" : "0";
			}
			return flag.ToString(CultureInfo.GetCultureInfo("en-US"));
		}
		return Convert.ToString(value, CultureInfo.GetCultureInfo("en-US"));
	}

	public static void SetPropertyValue(string value, object obj, PropertyInfo property)
	{
		if (property.PropertyType == typeof(bool) || property.PropertyType == typeof(bool?))
		{
			bool.TryParse(value, out var result);
			property.SetValue(obj, result);
		}
		else if (property.PropertyType == typeof(int) || property.PropertyType == typeof(int?))
		{
			string numberDecimalSeparator = CultureInfo.GetCultureInfo("en-US").NumberFormat.NumberDecimalSeparator;
			string text = value;
			if (text.Contains(numberDecimalSeparator))
			{
				text = text.Substring(0, text.IndexOf(numberDecimalSeparator));
			}
			int.TryParse(text, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.GetCultureInfo("en-US"), out var result2);
			property.SetValue(obj, result2);
		}
		else if (property.PropertyType == typeof(long) || property.PropertyType == typeof(long?))
		{
			string numberDecimalSeparator2 = CultureInfo.GetCultureInfo("en-US").NumberFormat.NumberDecimalSeparator;
			string text2 = value;
			if (text2.Contains(numberDecimalSeparator2))
			{
				text2 = text2.Substring(0, text2.IndexOf(numberDecimalSeparator2));
			}
			long.TryParse(text2, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.GetCultureInfo("en-US"), out var result3);
			property.SetValue(obj, result3);
		}
		else if (property.PropertyType == typeof(float) || property.PropertyType == typeof(float?))
		{
			float.TryParse(value.Replace("f", ""), NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.GetCultureInfo("en-US"), out var result4);
			property.SetValue(obj, result4);
		}
		else if (property.PropertyType == typeof(NullableValue<int>))
		{
			string numberDecimalSeparator3 = CultureInfo.GetCultureInfo("en-US").NumberFormat.NumberDecimalSeparator;
			string text3 = value;
			if (text3.Contains(numberDecimalSeparator3))
			{
				text3 = text3.Substring(0, text3.IndexOf(numberDecimalSeparator3));
			}
			int.TryParse(text3, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.GetCultureInfo("en-US"), out var result5);
			NullableValue<int> nullableValue = property.GetValue(obj) as NullableValue<int>;
			property.SetValue(obj, nullableValue.SetValue(hasValue: true, result5));
		}
		else if (property.PropertyType == typeof(NullableValue<long>))
		{
			string numberDecimalSeparator4 = CultureInfo.GetCultureInfo("en-US").NumberFormat.NumberDecimalSeparator;
			string text4 = value;
			if (text4.Contains(numberDecimalSeparator4))
			{
				text4 = text4.Substring(0, text4.IndexOf(numberDecimalSeparator4));
			}
			long.TryParse(text4, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.GetCultureInfo("en-US"), out var result6);
			NullableValue<long> nullableValue2 = property.GetValue(obj) as NullableValue<long>;
			property.SetValue(obj, nullableValue2.SetValue(hasValue: true, result6));
		}
		else if (property.PropertyType == typeof(NullableValue<float>))
		{
			float.TryParse(value.Replace("f", ""), NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.GetCultureInfo("en-US"), out var result7);
			NullableValue<float> nullableValue3 = property.GetValue(obj) as NullableValue<float>;
			property.SetValue(obj, nullableValue3.SetValue(hasValue: true, result7));
		}
		else if (property.PropertyType.IsSubclassOf(typeof(AggregateIniValue)))
		{
			(property.GetValue(obj) as AggregateIniValue)?.InitializeFromINIValue(value);
		}
		else
		{
			object obj2 = Convert.ChangeType(value, property.PropertyType, CultureInfo.GetCultureInfo("en-US"));
			if (obj2 is string)
			{
				obj2 = (obj2 as string).Trim('"');
			}
			property.SetValue(obj, obj2);
		}
	}

	public static bool SetPropertyValue(string value, object obj, PropertyInfo property, BaseIniFileEntryAttribute attribute)
	{
		if (property.PropertyType == typeof(bool) || property.PropertyType == typeof(bool?))
		{
			bool result;
			if (attribute.WriteBooleanAsInteger)
			{
				result = value.Equals("1", StringComparison.OrdinalIgnoreCase);
			}
			else
			{
				bool.TryParse(value, out result);
			}
			if (attribute.InvertBoolean)
			{
				result = !result;
			}
			property.SetValue(obj, result);
			return true;
		}
		if (property.PropertyType == typeof(int) || property.PropertyType == typeof(int?))
		{
			string numberDecimalSeparator = CultureInfo.GetCultureInfo("en-US").NumberFormat.NumberDecimalSeparator;
			string text = value;
			if (text.Contains(numberDecimalSeparator))
			{
				text = text.Substring(0, text.IndexOf(numberDecimalSeparator));
			}
			int.TryParse(text, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.GetCultureInfo("en-US"), out var result2);
			property.SetValue(obj, result2);
			return true;
		}
		if (property.PropertyType == typeof(long) || property.PropertyType == typeof(long?))
		{
			string numberDecimalSeparator2 = CultureInfo.GetCultureInfo("en-US").NumberFormat.NumberDecimalSeparator;
			string text2 = value;
			if (text2.Contains(numberDecimalSeparator2))
			{
				text2 = text2.Substring(0, text2.IndexOf(numberDecimalSeparator2));
			}
			long.TryParse(text2, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.GetCultureInfo("en-US"), out var result3);
			property.SetValue(obj, result3);
			return true;
		}
		if (property.PropertyType == typeof(float) || property.PropertyType == typeof(float?))
		{
			float.TryParse(value.Replace("f", ""), NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.GetCultureInfo("en-US"), out var result4);
			property.SetValue(obj, result4);
			return true;
		}
		if (property.PropertyType == typeof(NullableValue<int>))
		{
			string numberDecimalSeparator3 = CultureInfo.GetCultureInfo("en-US").NumberFormat.NumberDecimalSeparator;
			string text3 = value;
			if (text3.Contains(numberDecimalSeparator3))
			{
				text3 = text3.Substring(0, text3.IndexOf(numberDecimalSeparator3));
			}
			int.TryParse(text3, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.GetCultureInfo("en-US"), out var result5);
			NullableValue<int> nullableValue = property.GetValue(obj) as NullableValue<int>;
			property.SetValue(obj, nullableValue.SetValue(hasValue: true, result5));
			return true;
		}
		if (property.PropertyType == typeof(NullableValue<long>))
		{
			string numberDecimalSeparator4 = CultureInfo.GetCultureInfo("en-US").NumberFormat.NumberDecimalSeparator;
			string text4 = value;
			if (text4.Contains(numberDecimalSeparator4))
			{
				text4 = text4.Substring(0, text4.IndexOf(numberDecimalSeparator4));
			}
			long.TryParse(text4, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.GetCultureInfo("en-US"), out var result6);
			NullableValue<long> nullableValue2 = property.GetValue(obj) as NullableValue<long>;
			property.SetValue(obj, nullableValue2.SetValue(hasValue: true, result6));
			return true;
		}
		if (property.PropertyType == typeof(NullableValue<float>))
		{
			float.TryParse(value.Replace("f", ""), NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.GetCultureInfo("en-US"), out var result7);
			NullableValue<float> nullableValue3 = property.GetValue(obj) as NullableValue<float>;
			property.SetValue(obj, nullableValue3.SetValue(hasValue: true, result7));
			return true;
		}
		if (property.PropertyType.IsSubclassOf(typeof(AggregateIniValue)))
		{
			(property.GetValue(obj) as AggregateIniValue)?.InitializeFromINIValue(value);
			return true;
		}
		return false;
	}
}
