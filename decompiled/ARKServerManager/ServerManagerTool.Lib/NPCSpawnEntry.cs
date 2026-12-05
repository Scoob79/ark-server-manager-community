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
public class NPCSpawnEntry : AggregateIniValue, ISpawnIniValue
{
	public static readonly DependencyProperty AnEntryNameProperty = DependencyProperty.Register("AnEntryName", typeof(string), typeof(NPCSpawnEntry), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty EntryWeightProperty = DependencyProperty.Register("EntryWeight", typeof(float), typeof(NPCSpawnEntry), new PropertyMetadata(1f));

	public static readonly DependencyProperty NPCsToSpawnStringsProperty = DependencyProperty.Register("NPCsToSpawnStrings", typeof(string), typeof(NPCSpawnEntry), new PropertyMetadata(string.Empty));

	[DataMember]
	[AggregateIniValueEntry("")]
	[NPCSpawn(new NPCSpawnContainerType[]
	{
		NPCSpawnContainerType.Add,
		NPCSpawnContainerType.Override
	})]
	public string AnEntryName
	{
		get
		{
			return (string)GetValue(AnEntryNameProperty);
		}
		set
		{
			SetValue(AnEntryNameProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	[NPCSpawn(new NPCSpawnContainerType[]
	{
		NPCSpawnContainerType.Add,
		NPCSpawnContainerType.Override
	})]
	public float EntryWeight
	{
		get
		{
			return (float)GetValue(EntryWeightProperty);
		}
		set
		{
			SetValue(EntryWeightProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("", ValueWithinBrackets = true)]
	[NPCSpawn(new NPCSpawnContainerType[]
	{
		NPCSpawnContainerType.Add,
		NPCSpawnContainerType.Subtract,
		NPCSpawnContainerType.Override
	})]
	public string NPCsToSpawnStrings
	{
		get
		{
			return (string)GetValue(NPCsToSpawnStringsProperty);
		}
		set
		{
			SetValue(NPCsToSpawnStringsProperty, value);
		}
	}

	public bool IsValid => !string.IsNullOrWhiteSpace(NPCsToSpawnStrings);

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
		base.FromComplexINIValue(value);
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
		return stringBuilder.ToString();
	}

	public override string ToString()
	{
		return $"AnEntryName={AnEntryName}; EntryWeight={EntryWeight}; NPCsToSpawnStrings={NPCsToSpawnStrings}";
	}
}
