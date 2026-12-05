using System;
using System.Runtime.Serialization;
using System.Windows;
using ServerManagerTool.Common.Attibutes;
using ServerManagerTool.Common.Model;

namespace ServerManagerTool.Lib;

public class EngramAutoUnlock : AggregateIniValue
{
	public static readonly DependencyProperty EngramClassNameProperty = DependencyProperty.Register("EngramClassName", typeof(string), typeof(EngramAutoUnlock), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty LevelToAutoUnlockProperty = DependencyProperty.Register("LevelToAutoUnlock", typeof(int), typeof(EngramAutoUnlock), new PropertyMetadata(0));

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
	public int LevelToAutoUnlock
	{
		get
		{
			return (int)GetValue(LevelToAutoUnlockProperty);
		}
		set
		{
			SetValue(LevelToAutoUnlockProperty, value);
		}
	}

	public static EngramAutoUnlock FromINIValue(string iniValue)
	{
		EngramAutoUnlock engramAutoUnlock = new EngramAutoUnlock();
		engramAutoUnlock.InitializeFromINIValue(iniValue);
		return engramAutoUnlock;
	}

	public override string GetSortKey()
	{
		return null;
	}

	public override bool IsEquivalent(AggregateIniValue other)
	{
		return string.Equals(EngramClassName, ((EngramAutoUnlock)other).EngramClassName, StringComparison.OrdinalIgnoreCase);
	}

	public override string ToINIValue()
	{
		return base.ToINIValue();
	}
}
