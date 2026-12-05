using System;
using System.Runtime.Serialization;
using System.Windows;
using System.Xml.Serialization;
using ServerManagerTool.Common.Attibutes;
using ServerManagerTool.Common.Model;

namespace ServerManagerTool.Lib;

[DataContract]
public class DinoSpawn : AggregateIniValue
{
	public const bool DEFAULT_OVERRIDE_SPAWN_LIMIT_PERCENTAGE = true;

	public const float DEFAULT_SPAWN_LIMIT_PERCENTAGE = 1f;

	public const float DEFAULT_SPAWN_WEIGHT_MULTIPLIER = 1f;

	public static readonly DependencyProperty ClassNameProperty = DependencyProperty.Register("ClassName", typeof(string), typeof(DinoSpawn), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty ModProperty = DependencyProperty.Register("Mod", typeof(string), typeof(DinoSpawn), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty KnownDinoProperty = DependencyProperty.Register("KnownDino", typeof(bool), typeof(DinoSpawn), new PropertyMetadata(false));

	public static readonly DependencyProperty DinoNameTagProperty = DependencyProperty.Register("DinoNameTag", typeof(string), typeof(DinoSpawn), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty OverrideSpawnLimitPercentageProperty = DependencyProperty.Register("OverrideSpawnLimitPercentage", typeof(bool), typeof(DinoSpawn), new PropertyMetadata(true));

	public static readonly DependencyProperty SpawnLimitPercentageProperty = DependencyProperty.Register("SpawnLimitPercentage", typeof(float), typeof(DinoSpawn), new PropertyMetadata(1f));

	public static readonly DependencyProperty SpawnWeightMultiplierProperty = DependencyProperty.Register("SpawnWeightMultiplier", typeof(float), typeof(DinoSpawn), new PropertyMetadata(1f));

	[DataMember]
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
	public string Mod
	{
		get
		{
			return (string)GetValue(ModProperty);
		}
		set
		{
			SetValue(ModProperty, value);
		}
	}

	[DataMember]
	public bool KnownDino
	{
		get
		{
			return (bool)GetValue(KnownDinoProperty);
		}
		set
		{
			SetValue(KnownDinoProperty, value);
		}
	}

	[XmlElement(ElementName = "Name")]
	[DataMember]
	[AggregateIniValueEntry("")]
	public string DinoNameTag
	{
		get
		{
			return (string)GetValue(DinoNameTagProperty);
		}
		set
		{
			SetValue(DinoNameTagProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public bool OverrideSpawnLimitPercentage
	{
		get
		{
			return (bool)GetValue(OverrideSpawnLimitPercentageProperty);
		}
		set
		{
			SetValue(OverrideSpawnLimitPercentageProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public float SpawnLimitPercentage
	{
		get
		{
			return (float)GetValue(SpawnLimitPercentageProperty);
		}
		set
		{
			SetValue(SpawnLimitPercentageProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public float SpawnWeightMultiplier
	{
		get
		{
			return (float)GetValue(SpawnWeightMultiplierProperty);
		}
		set
		{
			SetValue(SpawnWeightMultiplierProperty, value);
		}
	}

	public string DisplayName => GameData.FriendlyCreatureNameForClass(ClassName);

	public string DisplayMod => GameData.FriendlyNameForClass("Mod_" + Mod, returnNullIfNotFound: true) ?? Mod;

	public static DinoSpawn FromINIValue(string iniValue)
	{
		DinoSpawn dinoSpawn = new DinoSpawn();
		dinoSpawn.InitializeFromINIValue(iniValue);
		return dinoSpawn;
	}

	public override string GetSortKey()
	{
		return DinoNameTag;
	}

	public override bool IsEquivalent(AggregateIniValue other)
	{
		return string.Equals(DinoNameTag, ((DinoSpawn)other).DinoNameTag, StringComparison.OrdinalIgnoreCase);
	}
}
