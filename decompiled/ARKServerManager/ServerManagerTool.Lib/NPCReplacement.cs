using System;
using System.Runtime.Serialization;
using System.Windows;
using ServerManagerTool.Common.Attibutes;
using ServerManagerTool.Common.Model;

namespace ServerManagerTool.Lib;

[DataContract]
public class NPCReplacement : AggregateIniValue
{
	public static readonly DependencyProperty FromClassNameProperty = DependencyProperty.Register("FromClassName", typeof(string), typeof(NPCReplacement), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty ToClassNameProperty = DependencyProperty.Register("ToClassName", typeof(string), typeof(NPCReplacement), new PropertyMetadata(string.Empty));

	[DataMember]
	[AggregateIniValueEntry("")]
	public string FromClassName
	{
		get
		{
			return (string)GetValue(FromClassNameProperty);
		}
		set
		{
			SetValue(FromClassNameProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public string ToClassName
	{
		get
		{
			return (string)GetValue(ToClassNameProperty);
		}
		set
		{
			SetValue(ToClassNameProperty, value);
		}
	}

	public static NPCReplacement FromINIValue(string iniValue)
	{
		NPCReplacement nPCReplacement = new NPCReplacement();
		nPCReplacement.InitializeFromINIValue(iniValue);
		return nPCReplacement;
	}

	public override string GetSortKey()
	{
		return FromClassName;
	}

	public override bool IsEquivalent(AggregateIniValue other)
	{
		return string.Equals(FromClassName, ((NPCReplacement)other).FromClassName, StringComparison.OrdinalIgnoreCase);
	}

	public override bool ShouldSave()
	{
		return !string.Equals(FromClassName, ToClassName, StringComparison.OrdinalIgnoreCase);
	}
}
