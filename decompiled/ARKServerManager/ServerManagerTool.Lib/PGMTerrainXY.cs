using System;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text;
using System.Windows;
using ServerManagerTool.Common.Attibutes;
using ServerManagerTool.Common.Model;
using ServerManagerTool.Common.Utils;

namespace ServerManagerTool.Lib;

[DataContract]
public class PGMTerrainXY : AggregateIniValue
{
	public static readonly DependencyProperty XProperty = DependencyProperty.Register("X", typeof(float), typeof(PGMTerrainXY), new PropertyMetadata(1f));

	public static readonly DependencyProperty YProperty = DependencyProperty.Register("Y", typeof(float), typeof(PGMTerrainXY), new PropertyMetadata(1f));

	[DataMember]
	[AggregateIniValueEntry("")]
	public float X
	{
		get
		{
			return (float)GetValue(XProperty);
		}
		set
		{
			SetValue(XProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public float Y
	{
		get
		{
			return (float)GetValue(YProperty);
		}
		set
		{
			SetValue(YProperty, value);
		}
	}

	public PGMTerrainXY()
	{
	}

	public PGMTerrainXY(float x, float y)
	{
		X = x;
		Y = y;
	}

	public override string GetSortKey()
	{
		return null;
	}

	public override bool IsEquivalent(AggregateIniValue other)
	{
		return false;
	}

	public override void InitializeFromINIValue(string value)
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
		value = value.Trim('(', ')', ' ');
		string[] array = value.Split(',');
		foreach (string obj in array)
		{
			string[] array2 = obj.Split(new char[1] { '=' }, 2);
			if (array2.Length != 2)
			{
				continue;
			}
			string key = array2[0].Trim();
			string value2 = array2[1].Trim();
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

	public override string ToINIValue()
	{
		GetPropertyInfos();
		if (Properties.Count == 0)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("(");
		string value = "";
		foreach (PropertyInfo item in Properties.OrderBy((PropertyInfo p) => p.Name))
		{
			stringBuilder.Append(value);
			AggregateIniValueEntryAttribute aggregateIniValueEntryAttribute = item.GetCustomAttributes(typeof(AggregateIniValueEntryAttribute), inherit: false).OfType<AggregateIniValueEntryAttribute>().FirstOrDefault();
			string text = (string.IsNullOrWhiteSpace(aggregateIniValueEntryAttribute?.Key) ? item.Name : aggregateIniValueEntryAttribute.Key);
			string propertyValue = StringUtils.GetPropertyValue(item.GetValue(this), item);
			stringBuilder.Append(text + "=" + propertyValue);
			value = ','.ToString();
		}
		stringBuilder.Append(")");
		return stringBuilder.ToString();
	}
}
