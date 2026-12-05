using System;
using System.Runtime.Serialization;
using System.Windows;
using ServerManagerTool.Common.Attibutes;
using ServerManagerTool.Common.Model;

namespace ServerManagerTool.Lib;

[DataContract]
public class ClassMultiplier : AggregateIniValue
{
	public const float DEFAULT_MULTIPLIER = 1f;

	public static readonly DependencyProperty ClassNameProperty = DependencyProperty.Register("ClassName", typeof(string), typeof(ClassMultiplier), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty MultiplierProperty = DependencyProperty.Register("Multiplier", typeof(float), typeof(ClassMultiplier), new PropertyMetadata(1f));

	[DataMember]
	[AggregateIniValueEntry("")]
	public string ClassName
	{
		get
		{
			return (string)GetValue(ClassNameProperty);
		}
		set
		{
			SetValue(ClassNameProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public float Multiplier
	{
		get
		{
			return (float)GetValue(MultiplierProperty);
		}
		set
		{
			SetValue(MultiplierProperty, value);
		}
	}

	public virtual string DisplayName => GameData.FriendlyNameForClass(ClassName);

	public static ClassMultiplier FromINIValue(string iniValue)
	{
		ClassMultiplier classMultiplier = new ClassMultiplier();
		classMultiplier.InitializeFromINIValue(iniValue);
		return classMultiplier;
	}

	public override string GetSortKey()
	{
		return GameData.FriendlyNameForClass(ClassName);
	}

	public override bool IsEquivalent(AggregateIniValue other)
	{
		return string.Equals(ClassName, ((ClassMultiplier)other).ClassName, StringComparison.OrdinalIgnoreCase);
	}
}
