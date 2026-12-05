using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text;
using System.Windows;
using ServerManagerTool.Common.Attibutes;
using ServerManagerTool.Common.Interfaces;
using ServerManagerTool.Common.Model;
using ServerManagerTool.Common.Utils;
using ServerManagerTool.Enums;
using ServerManagerTool.Interface;

namespace ServerManagerTool.Lib;

[DataContract]
public class NPCSpawnContainer : AggregateIniValue, ISpawnIniValue
{
	[DataMember]
	public Guid UniqueId = Guid.NewGuid();

	public static readonly DependencyProperty NPCSpawnEntriesContainerClassStringProperty = DependencyProperty.Register("NPCSpawnEntriesContainerClassString", typeof(string), typeof(NPCSpawnContainer), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty NPCSpawnEntriesProperty = DependencyProperty.Register("NPCSpawnEntries", typeof(NPCSpawnList<NPCSpawnEntry>), typeof(NPCSpawnContainer), new PropertyMetadata(null));

	public static readonly DependencyProperty NPCSpawnLimitsProperty = DependencyProperty.Register("NPCSpawnLimits", typeof(NPCSpawnList<NPCSpawnLimit>), typeof(NPCSpawnContainer), new PropertyMetadata(null));

	[DataMember]
	[AggregateIniValueEntry("")]
	[NPCSpawn(new NPCSpawnContainerType[]
	{
		NPCSpawnContainerType.Add,
		NPCSpawnContainerType.Subtract,
		NPCSpawnContainerType.Override
	})]
	public string NPCSpawnEntriesContainerClassString
	{
		get
		{
			return (string)GetValue(NPCSpawnEntriesContainerClassStringProperty);
		}
		set
		{
			SetValue(NPCSpawnEntriesContainerClassStringProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("", ValueWithinBrackets = true, ListValueWithinBrackets = true)]
	[NPCSpawn(new NPCSpawnContainerType[]
	{
		NPCSpawnContainerType.Add,
		NPCSpawnContainerType.Subtract,
		NPCSpawnContainerType.Override
	})]
	public NPCSpawnList<NPCSpawnEntry> NPCSpawnEntries
	{
		get
		{
			return (NPCSpawnList<NPCSpawnEntry>)GetValue(NPCSpawnEntriesProperty);
		}
		set
		{
			SetValue(NPCSpawnEntriesProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("", ValueWithinBrackets = true, ListValueWithinBrackets = true)]
	[NPCSpawn(new NPCSpawnContainerType[]
	{
		NPCSpawnContainerType.Add,
		NPCSpawnContainerType.Subtract,
		NPCSpawnContainerType.Override
	})]
	public NPCSpawnList<NPCSpawnLimit> NPCSpawnLimits
	{
		get
		{
			return (NPCSpawnList<NPCSpawnLimit>)GetValue(NPCSpawnLimitsProperty);
		}
		set
		{
			SetValue(NPCSpawnLimitsProperty, value);
		}
	}

	public bool IsValid
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(NPCSpawnEntriesContainerClassString))
			{
				return NPCSpawnEntries.Count == NPCSpawnLimits.Count;
			}
			return false;
		}
	}

	public NPCSpawnContainer()
	{
		NPCSpawnEntries = new NPCSpawnList<NPCSpawnEntry>(null);
		NPCSpawnLimits = new NPCSpawnList<NPCSpawnLimit>(null);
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
		if (!string.IsNullOrWhiteSpace(value))
		{
			string text = value.Split(new char[1] { '=' }, 2)[1].Trim(' ');
			if (text.StartsWith("("))
			{
				text = text.Substring(1);
			}
			if (text.EndsWith(")"))
			{
				text = text.Substring(0, text.Length - 1);
			}
			base.FromComplexINIValue(text);
		}
	}

	public override string ToINIValue()
	{
		throw new NotImplementedException();
	}

	public string ToIniValue(NPCSpawnContainerType containerType)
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
			NPCSpawnAttribute nPCSpawnAttribute = property.GetCustomAttributes(typeof(NPCSpawnAttribute), inherit: false).OfType<NPCSpawnAttribute>().FirstOrDefault();
			bool? obj;
			if (nPCSpawnAttribute == null)
			{
				obj = null;
			}
			else
			{
				List<NPCSpawnContainerType> containerTypes = nPCSpawnAttribute.ContainerTypes;
				obj = ((containerTypes != null) ? new bool?(!containerTypes.Contains(containerType)) : ((bool?)null));
			}
			bool? flag = obj;
			if (flag == true)
			{
				continue;
			}
			stringBuilder.Append(value);
			AggregateIniValueEntryAttribute aggregateIniValueEntryAttribute = property.GetCustomAttributes(typeof(AggregateIniValueEntryAttribute), inherit: false).OfType<AggregateIniValueEntryAttribute>().FirstOrDefault();
			string text = (string.IsNullOrWhiteSpace(aggregateIniValueEntryAttribute?.Key) ? property.Name : aggregateIniValueEntryAttribute.Key);
			stringBuilder.Append(text + "=");
			if (aggregateIniValueEntryAttribute != null && aggregateIniValueEntryAttribute.ValueWithinBrackets)
			{
				stringBuilder.Append("(");
			}
			object value2 = property.GetValue(this);
			if (value2 is ISpawnIniValuesCollection spawnIniValuesCollection)
			{
				IEnumerable<string> enumerable = spawnIniValuesCollection.ToIniValues(containerType);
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
			}
			else if (value2 is IIniValuesCollection iniValuesCollection)
			{
				IEnumerable<string> enumerable2 = iniValuesCollection.ToIniValues();
				string value4 = "";
				foreach (string item2 in enumerable2)
				{
					stringBuilder.Append(value4);
					if (aggregateIniValueEntryAttribute != null && aggregateIniValueEntryAttribute.ListValueWithinBrackets)
					{
						stringBuilder.Append("(" + item2 + ")");
					}
					else
					{
						stringBuilder.Append(item2);
					}
					value4 = ','.ToString();
				}
			}
			else
			{
				string propertyValue = StringUtils.GetPropertyValue(value2, property);
				stringBuilder.Append(propertyValue);
			}
			if (aggregateIniValueEntryAttribute != null && aggregateIniValueEntryAttribute.ValueWithinBrackets)
			{
				stringBuilder.Append(")");
			}
			value = ','.ToString();
		}
		stringBuilder.Append(")");
		return stringBuilder.ToString();
	}

	public override string ToString()
	{
		return $"{NPCSpawnEntriesContainerClassString}; NPCSpawnEntries={NPCSpawnEntries.Count}; NPCSpawnLimits={NPCSpawnLimits.Count}";
	}
}
