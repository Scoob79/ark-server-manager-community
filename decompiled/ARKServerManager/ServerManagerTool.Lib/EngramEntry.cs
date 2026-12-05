using System;
using System.Runtime.Serialization;
using System.Windows;
using ServerManagerTool.Common.Attibutes;
using ServerManagerTool.Common.Model;

namespace ServerManagerTool.Lib;

[DataContract]
public class EngramEntry : AggregateIniValue
{
	public static readonly DependencyProperty EngramClassNameProperty = DependencyProperty.Register("EngramClassName", typeof(string), typeof(EngramEntry), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty EngramLevelRequirementProperty = DependencyProperty.Register("EngramLevelRequirement", typeof(int), typeof(EngramEntry), new PropertyMetadata(0));

	public static readonly DependencyProperty EngramPointsCostProperty = DependencyProperty.Register("EngramPointsCost", typeof(int), typeof(EngramEntry), new PropertyMetadata(0));

	public static readonly DependencyProperty EngramHiddenProperty = DependencyProperty.Register("EngramHidden", typeof(bool), typeof(EngramEntry), new PropertyMetadata(false));

	public static readonly DependencyProperty RemoveEngramPreReqProperty = DependencyProperty.Register("RemoveEngramPreReq", typeof(bool), typeof(EngramEntry), new PropertyMetadata(false));

	[DataMember]
	[AggregateIniValueEntry("")]
	public string EngramClassName
	{
		get
		{
			return (string)GetValue(EngramClassNameProperty);
		}
		set
		{
			SetValue(EngramClassNameProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public int EngramLevelRequirement
	{
		get
		{
			return (int)GetValue(EngramLevelRequirementProperty);
		}
		set
		{
			SetValue(EngramLevelRequirementProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public int EngramPointsCost
	{
		get
		{
			return (int)GetValue(EngramPointsCostProperty);
		}
		set
		{
			SetValue(EngramPointsCostProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public bool EngramHidden
	{
		get
		{
			return (bool)GetValue(EngramHiddenProperty);
		}
		set
		{
			SetValue(EngramHiddenProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public bool RemoveEngramPreReq
	{
		get
		{
			return (bool)GetValue(RemoveEngramPreReqProperty);
		}
		set
		{
			SetValue(RemoveEngramPreReqProperty, value);
		}
	}

	public static EngramEntry FromINIValue(string iniValue)
	{
		EngramEntry engramEntry = new EngramEntry();
		engramEntry.InitializeFromINIValue(iniValue);
		return engramEntry;
	}

	public override string GetSortKey()
	{
		return null;
	}

	public override void InitializeFromINIValue(string value)
	{
		base.InitializeFromINIValue(value);
	}

	public override bool IsEquivalent(AggregateIniValue other)
	{
		return string.Equals(EngramClassName, ((EngramEntry)other).EngramClassName, StringComparison.OrdinalIgnoreCase);
	}

	public override string ToINIValue()
	{
		return base.ToINIValue();
	}
}
