using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows;
using ServerManagerTool.Common.Attibutes;
using ServerManagerTool.Common.Interfaces;
using ServerManagerTool.Common.Utils;

namespace ServerManagerTool.Common.Model;

public abstract class AggregateIniValue : DependencyObject
{
	protected const char DELIMITER = ',';

	protected readonly List<PropertyInfo> Properties = new List<PropertyInfo>();

	public T Duplicate<T>() where T : AggregateIniValue, new()
	{
		GetPropertyInfos(allProperties: true);
		T val = new T();
		foreach (PropertyInfo item in Properties.Where((PropertyInfo prop) => prop.CanWrite))
		{
			item.SetValue(val, item.GetValue(this));
		}
		return val;
	}

	public static T FromINIValue<T>(string value) where T : AggregateIniValue, new()
	{
		T val = new T();
		val.InitializeFromINIValue(value);
		return val;
	}

	protected void GetPropertyInfos(bool allProperties = false)
	{
		if (Properties.Count != 0)
		{
			return;
		}
		if (allProperties)
		{
			Properties.AddRange(GetType().GetProperties());
			return;
		}
		Properties.AddRange(from p in GetType().GetProperties()
			where p.GetCustomAttribute(typeof(AggregateIniValueEntryAttribute)) != null
			select p);
	}

	public abstract string GetSortKey();

	public virtual void InitializeFromINIValue(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return;
		}
		GetPropertyInfos();
		if (Properties.Count == 0)
		{
			return;
		}
		string[] array = value.Split(new char[1] { '=' }, 2);
		value = array[1].Trim('(', ')', ' ');
		string[] array2 = value.Split(',');
		foreach (string obj in array2)
		{
			array = obj.Split('=');
			if (array.Length != 2)
			{
				continue;
			}
			string key = array[0].Trim();
			string value2 = array[1].Trim();
			PropertyInfo propertyInfo = Properties.FirstOrDefault((PropertyInfo p) => string.Equals(p.Name, key, StringComparison.OrdinalIgnoreCase));
			if (propertyInfo != null)
			{
				StringUtils.SetPropertyValue(value2, this, propertyInfo);
				continue;
			}
			propertyInfo = Properties.FirstOrDefault((PropertyInfo f) => f.GetCustomAttributes(typeof(AggregateIniValueEntryAttribute), inherit: false).OfType<AggregateIniValueEntryAttribute>().Any((AggregateIniValueEntryAttribute a) => string.Equals(a.Key, key, StringComparison.OrdinalIgnoreCase)));
			if (propertyInfo != null)
			{
				StringUtils.SetPropertyValue(value2, this, propertyInfo);
			}
		}
	}

	public abstract bool IsEquivalent(AggregateIniValue other);

	public virtual bool ShouldSave()
	{
		return true;
	}

	public static object SortKeySelector(AggregateIniValue arg)
	{
		return arg.GetSortKey();
	}

	public virtual string ToINIValue()
	{
		GetPropertyInfos();
		if (Properties.Count == 0)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("(");
		string value = "";
		foreach (PropertyInfo property in Properties)
		{
			stringBuilder.Append(value);
			AggregateIniValueEntryAttribute aggregateIniValueEntryAttribute = property.GetCustomAttributes(typeof(AggregateIniValueEntryAttribute), inherit: false).OfType<AggregateIniValueEntryAttribute>().FirstOrDefault();
			string text = (string.IsNullOrWhiteSpace(aggregateIniValueEntryAttribute?.Key) ? property.Name : aggregateIniValueEntryAttribute.Key);
			string propertyValue = StringUtils.GetPropertyValue(property.GetValue(this), property, aggregateIniValueEntryAttribute?.QuotedString ?? true);
			if (aggregateIniValueEntryAttribute == null || !aggregateIniValueEntryAttribute.ExcludeIfEmpty || !string.IsNullOrWhiteSpace(propertyValue))
			{
				if (aggregateIniValueEntryAttribute == null || !aggregateIniValueEntryAttribute.ExcludePropertyName)
				{
					stringBuilder.Append(text + "=");
				}
				stringBuilder.Append(propertyValue ?? "");
				value = ','.ToString();
			}
		}
		stringBuilder.Append(")");
		return stringBuilder.ToString();
	}

	public override string ToString()
	{
		return ToINIValue();
	}

	protected virtual void FromComplexINIValue(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return;
		}
		GetPropertyInfos();
		if (Properties.Count == 0)
		{
			return;
		}
		string valueString = value.Trim(' ');
		IEnumerable<string> source = SplitCollectionValues(valueString, ',');
		foreach (PropertyInfo property in Properties)
		{
			AggregateIniValueEntryAttribute aggregateIniValueEntryAttribute = property.GetCustomAttributes(typeof(AggregateIniValueEntryAttribute), inherit: false).OfType<AggregateIniValueEntryAttribute>().FirstOrDefault();
			string propertyName = (string.IsNullOrWhiteSpace(aggregateIniValueEntryAttribute?.Key) ? property.Name : aggregateIniValueEntryAttribute.Key);
			string text = source.FirstOrDefault((string p) => p.StartsWith(propertyName + "="));
			if (text == null)
			{
				continue;
			}
			string text2 = text.Split(new char[1] { '=' }, 2)[1].Trim(',', ' ');
			if (aggregateIniValueEntryAttribute != null && aggregateIniValueEntryAttribute.ValueWithinBrackets)
			{
				if (text2.StartsWith("("))
				{
					text2 = text2.Substring(1);
				}
				if (text2.EndsWith(")"))
				{
					text2 = text2.Substring(0, text2.Length - 1);
				}
			}
			if (property.GetValue(this) is IIniValuesCollection iniValuesCollection)
			{
				IEnumerable<string> enumerable = from v in SplitCollectionValues(text2, ',')
					where !string.IsNullOrWhiteSpace(v)
					select v;
				if (aggregateIniValueEntryAttribute != null && aggregateIniValueEntryAttribute.ListValueWithinBrackets)
				{
					enumerable = enumerable.Select((string v) => v.Substring(1));
					enumerable = enumerable.Select((string v) => v.Substring(0, v.Length - 1));
				}
				iniValuesCollection.FromIniValues(enumerable);
			}
			else
			{
				StringUtils.SetPropertyValue(text2, this, property);
			}
		}
	}

	protected virtual string ToComplexINIValue(bool resultWithinBrackets)
	{
		GetPropertyInfos();
		if (Properties.Count == 0)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		if (resultWithinBrackets)
		{
			stringBuilder.Append("(");
		}
		string value = "";
		foreach (PropertyInfo property in Properties)
		{
			AggregateIniValueEntryAttribute aggregateIniValueEntryAttribute = property.GetCustomAttributes(typeof(AggregateIniValueEntryAttribute), inherit: false).OfType<AggregateIniValueEntryAttribute>().FirstOrDefault();
			string text = (string.IsNullOrWhiteSpace(aggregateIniValueEntryAttribute?.Key) ? property.Name : aggregateIniValueEntryAttribute.Key);
			object value2 = property.GetValue(this);
			if (value2 is IIniValuesCollection iniValuesCollection)
			{
				stringBuilder.Append(value);
				stringBuilder.Append(text + "=");
				if (aggregateIniValueEntryAttribute != null && aggregateIniValueEntryAttribute.ValueWithinBrackets)
				{
					stringBuilder.Append("(");
				}
				IEnumerable<string> enumerable = iniValuesCollection.ToIniValues();
				string value3 = "";
				foreach (string item in enumerable)
				{
					stringBuilder.Append(value3);
					if (aggregateIniValueEntryAttribute != null && aggregateIniValueEntryAttribute.ListValueWithinBrackets)
					{
						stringBuilder.Append("(" + item + ")");
					}
					else
					{
						stringBuilder.Append(item);
					}
					value3 = ','.ToString();
				}
				if (aggregateIniValueEntryAttribute != null && aggregateIniValueEntryAttribute.ValueWithinBrackets)
				{
					stringBuilder.Append(")");
				}
				value = ','.ToString();
			}
			else if ((aggregateIniValueEntryAttribute == null || !aggregateIniValueEntryAttribute.ExcludeIfEmpty || !(value2 is string) || !string.IsNullOrWhiteSpace(value2.ToString())) && (aggregateIniValueEntryAttribute == null || !aggregateIniValueEntryAttribute.ExcludeIfFalse || !(value2 is bool) || (bool)value2))
			{
				string propertyValue = StringUtils.GetPropertyValue(value2, property, aggregateIniValueEntryAttribute?.QuotedString ?? true);
				stringBuilder.Append(value);
				if (aggregateIniValueEntryAttribute == null || !aggregateIniValueEntryAttribute.ExcludePropertyName)
				{
					stringBuilder.Append(text + "=");
				}
				if (aggregateIniValueEntryAttribute != null && aggregateIniValueEntryAttribute.ValueWithinBrackets)
				{
					stringBuilder.Append("(");
				}
				stringBuilder.Append(propertyValue);
				if (aggregateIniValueEntryAttribute != null && aggregateIniValueEntryAttribute.ValueWithinBrackets)
				{
					stringBuilder.Append(")");
				}
				value = ','.ToString();
			}
		}
		if (resultWithinBrackets)
		{
			stringBuilder.Append(")");
		}
		return stringBuilder.ToString();
	}

	protected IEnumerable<string> SplitCollectionValues(string valueString, char delimiter)
	{
		if (string.IsNullOrWhiteSpace(valueString))
		{
			return new string[0];
		}
		string text = valueString.Trim();
		if (text.Count((char c2) => c2.Equals(delimiter)) == 0)
		{
			return new string[1] { text };
		}
		List<string> list = new List<string>();
		int num = 0;
		int num2 = 0;
		for (int num3 = 0; num3 < text.Length; num3++)
		{
			char c = text[num3];
			switch (c)
			{
			case '(':
				num++;
				continue;
			case ')':
				num--;
				continue;
			}
			if (c == delimiter && num == 0)
			{
				list.Add(text.Substring(num2, num3 - num2));
				num2 = num3 + 1;
			}
		}
		list.Add(text.Substring(num2));
		return list;
	}

	public void Update(AggregateIniValue other)
	{
		if (other == null)
		{
			return;
		}
		GetPropertyInfos();
		other.GetPropertyInfos();
		foreach (PropertyInfo propInfo in Properties)
		{
			PropertyInfo propertyInfo = other.Properties.FirstOrDefault((PropertyInfo p) => p.Name.Equals(propInfo.Name, StringComparison.OrdinalIgnoreCase));
			if (!(propertyInfo == null))
			{
				StringUtils.SetPropertyValue(StringUtils.GetPropertyValue(propertyInfo.GetValue(other), propInfo), this, propInfo);
			}
		}
	}
}
