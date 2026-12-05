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
public class PGMTerrain : AggregateIniValue
{
	private new const char DELIMITER = ';';

	public static readonly DependencyProperty MapSeedProperty = DependencyProperty.Register("MapSeed", typeof(int), typeof(PGMTerrain), new PropertyMetadata(999));

	public static readonly DependencyProperty LandscapeRadiusProperty = DependencyProperty.Register("LandscapeRadius", typeof(float), typeof(PGMTerrain), new PropertyMetadata(1f));

	public static readonly DependencyProperty WaterFrequencyProperty = DependencyProperty.Register("WaterFrequency", typeof(float), typeof(PGMTerrain), new PropertyMetadata(5f));

	public static readonly DependencyProperty MountainsFrequencyProperty = DependencyProperty.Register("MountainsFrequency", typeof(float), typeof(PGMTerrain), new PropertyMetadata(12f));

	public static readonly DependencyProperty MountainsSlopeProperty = DependencyProperty.Register("MountainsSlope", typeof(float), typeof(PGMTerrain), new PropertyMetadata(1.8f));

	public static readonly DependencyProperty MountainsHeightProperty = DependencyProperty.Register("MountainsHeight", typeof(float), typeof(PGMTerrain), new PropertyMetadata(1.25f));

	public static readonly DependencyProperty TurbulencePowerProperty = DependencyProperty.Register("TurbulencePower", typeof(float), typeof(PGMTerrain), new PropertyMetadata(0.0125f));

	public static readonly DependencyProperty ShoreSlopeProperty = DependencyProperty.Register("ShoreSlope", typeof(float), typeof(PGMTerrain), new PropertyMetadata(1f));

	public static readonly DependencyProperty WaterLevelProperty = DependencyProperty.Register("WaterLevel", typeof(float), typeof(PGMTerrain), new PropertyMetadata(-0.72f));

	public static readonly DependencyProperty ShoreLineEndProperty = DependencyProperty.Register("ShoreLineEnd", typeof(float), typeof(PGMTerrain), new PropertyMetadata(-0.715f));

	public static readonly DependencyProperty GrassDensityProperty = DependencyProperty.Register("GrassDensity", typeof(float), typeof(PGMTerrain), new PropertyMetadata(1f));

	public static readonly DependencyProperty JungleGrassDensityProperty = DependencyProperty.Register("JungleGrassDensity", typeof(float), typeof(PGMTerrain), new PropertyMetadata(0.02f));

	public static readonly DependencyProperty OceanFloorLevelProperty = DependencyProperty.Register("OceanFloorLevel", typeof(float), typeof(PGMTerrain), new PropertyMetadata(-1f));

	public static readonly DependencyProperty SnowBiomeSizeProperty = DependencyProperty.Register("SnowBiomeSize", typeof(float), typeof(PGMTerrain), new PropertyMetadata(0.3f));

	public static readonly DependencyProperty RedWoodBiomeSizeProperty = DependencyProperty.Register("RedWoodBiomeSize", typeof(float), typeof(PGMTerrain), new PropertyMetadata(0.075f));

	public static readonly DependencyProperty MountainBiomeStartProperty = DependencyProperty.Register("MountainBiomeStart", typeof(float), typeof(PGMTerrain), new PropertyMetadata(-0.55f));

	public static readonly DependencyProperty MountainsTreeDensityProperty = DependencyProperty.Register("MountainsTreeDensity", typeof(float), typeof(PGMTerrain), new PropertyMetadata(0.01f));

	public static readonly DependencyProperty JungleBiomeStartProperty = DependencyProperty.Register("JungleBiomeStart", typeof(float), typeof(PGMTerrain), new PropertyMetadata(-0.65f));

	public static readonly DependencyProperty IslandBorderCurveExponentProperty = DependencyProperty.Register("IslandBorderCurveExponent", typeof(float), typeof(PGMTerrain), new PropertyMetadata(4f));

	public static readonly DependencyProperty MaxSpawnPointHeightProperty = DependencyProperty.Register("MaxSpawnPointHeight", typeof(float), typeof(PGMTerrain), new PropertyMetadata(0.1f));

	public static readonly DependencyProperty MountainGrassDensityProperty = DependencyProperty.Register("MountainGrassDensity", typeof(float), typeof(PGMTerrain), new PropertyMetadata(0.05f));

	public static readonly DependencyProperty SnowMountainGrassDensityProperty = DependencyProperty.Register("SnowMountainGrassDensity", typeof(float), typeof(PGMTerrain), new PropertyMetadata(0.15f));

	public static readonly DependencyProperty SnowGrassDensityProperty = DependencyProperty.Register("SnowGrassDensity", typeof(float), typeof(PGMTerrain), new PropertyMetadata(0.25f));

	public static readonly DependencyProperty UnderwaterObjectsDensityProperty = DependencyProperty.Register("UnderwaterObjectsDensity", typeof(float), typeof(PGMTerrain), new PropertyMetadata(0.5f));

	public static readonly DependencyProperty SnowMountainsTreeDensityProperty = DependencyProperty.Register("SnowMountainsTreeDensity", typeof(float), typeof(PGMTerrain), new PropertyMetadata(0.01f));

	public static readonly DependencyProperty TreeDensityProperty = DependencyProperty.Register("TreeDensity", typeof(float), typeof(PGMTerrain), new PropertyMetadata(0.003f));

	public static readonly DependencyProperty JungleTreeDensityProperty = DependencyProperty.Register("JungleTreeDensity", typeof(float), typeof(PGMTerrain), new PropertyMetadata(0.66f));

	public static readonly DependencyProperty RedWoodTreeDensityProperty = DependencyProperty.Register("RedWoodTreeDensity", typeof(float), typeof(PGMTerrain), new PropertyMetadata(0.35f));

	public static readonly DependencyProperty SnowTreeDensityProperty = DependencyProperty.Register("SnowTreeDensity", typeof(float), typeof(PGMTerrain), new PropertyMetadata(1f));

	public static readonly DependencyProperty RedwoodGrassDensityProperty = DependencyProperty.Register("RedwoodGrassDensity", typeof(float), typeof(PGMTerrain), new PropertyMetadata(0.1f));

	public static readonly DependencyProperty ShoreTreeDensityProperty = DependencyProperty.Register("ShoreTreeDensity", typeof(float), typeof(PGMTerrain), new PropertyMetadata(0.05f));

	public static readonly DependencyProperty SnowShoreTreeDensityProperty = DependencyProperty.Register("SnowShoreTreeDensity", typeof(float), typeof(PGMTerrain), new PropertyMetadata(0.025f));

	public static readonly DependencyProperty DeepWaterBiomesDepthProperty = DependencyProperty.Register("DeepWaterBiomesDepth", typeof(float), typeof(PGMTerrain), new PropertyMetadata(-0.24f));

	public static readonly DependencyProperty InlandWaterObjectsDensityProperty = DependencyProperty.Register("InlandWaterObjectsDensity", typeof(float), typeof(PGMTerrain), new PropertyMetadata(0.5f));

	public static readonly DependencyProperty ShorelineStartOffsetProperty = DependencyProperty.Register("ShorelineStartOffset", typeof(float), typeof(PGMTerrain), new PropertyMetadata(0.01f));

	public static readonly DependencyProperty ShorelineThicknessProperty = DependencyProperty.Register("ShorelineThickness", typeof(float), typeof(PGMTerrain), new PropertyMetadata(0.0015f));

	public static readonly DependencyProperty TreesGroundSlopeAccuracyProperty = DependencyProperty.Register("TreesGroundSlopeAccuracy", typeof(float), typeof(PGMTerrain), new PropertyMetadata(0.5f));

	public static readonly DependencyProperty ErosionStepsProperty = DependencyProperty.Register("ErosionSteps", typeof(int), typeof(PGMTerrain), new PropertyMetadata(4));

	public static readonly DependencyProperty ErosionStrengthProperty = DependencyProperty.Register("ErosionStrength", typeof(float), typeof(PGMTerrain), new PropertyMetadata(0.75f));

	public static readonly DependencyProperty DepositionStrengthProperty = DependencyProperty.Register("DepositionStrength", typeof(float), typeof(PGMTerrain), new PropertyMetadata(0.5f));

	public static readonly DependencyProperty MountainGeneralTreesPercentProperty = DependencyProperty.Register("MountainGeneralTreesPercent", typeof(float), typeof(PGMTerrain), new PropertyMetadata(0.1f));

	public static readonly DependencyProperty SnowBiomeLocationProperty = DependencyProperty.Register("SnowBiomeLocation", typeof(PGMTerrainXY), typeof(PGMTerrain), new PropertyMetadata(null));

	public static readonly DependencyProperty RedWoodForestBiomeLocationProperty = DependencyProperty.Register("RedWoodForestBiomeLocation", typeof(PGMTerrainXY), typeof(PGMTerrain), new PropertyMetadata(null));

	public static readonly DependencyProperty NorthRegion1StartProperty = DependencyProperty.Register("NorthRegion1Start", typeof(PGMTerrainXY), typeof(PGMTerrain), new PropertyMetadata(null));

	public static readonly DependencyProperty NorthRegion1EndProperty = DependencyProperty.Register("NorthRegion1End", typeof(PGMTerrainXY), typeof(PGMTerrain), new PropertyMetadata(null));

	public static readonly DependencyProperty NorthRegion2StartProperty = DependencyProperty.Register("NorthRegion2Start", typeof(PGMTerrainXY), typeof(PGMTerrain), new PropertyMetadata(null));

	public static readonly DependencyProperty NorthRegion2EndProperty = DependencyProperty.Register("NorthRegion2End", typeof(PGMTerrainXY), typeof(PGMTerrain), new PropertyMetadata(null));

	public static readonly DependencyProperty NorthRegion3StartProperty = DependencyProperty.Register("NorthRegion3Start", typeof(PGMTerrainXY), typeof(PGMTerrain), new PropertyMetadata(null));

	public static readonly DependencyProperty NorthRegion3EndProperty = DependencyProperty.Register("NorthRegion3End", typeof(PGMTerrainXY), typeof(PGMTerrain), new PropertyMetadata(null));

	public static readonly DependencyProperty SouthRegion1StartProperty = DependencyProperty.Register("SouthRegion1Start", typeof(PGMTerrainXY), typeof(PGMTerrain), new PropertyMetadata(null));

	public static readonly DependencyProperty SouthRegion1EndProperty = DependencyProperty.Register("SouthRegion1End", typeof(PGMTerrainXY), typeof(PGMTerrain), new PropertyMetadata(null));

	public static readonly DependencyProperty SouthRegion2StartProperty = DependencyProperty.Register("SouthRegion2Start", typeof(PGMTerrainXY), typeof(PGMTerrain), new PropertyMetadata(null));

	public static readonly DependencyProperty SouthRegion2EndProperty = DependencyProperty.Register("SouthRegion2End", typeof(PGMTerrainXY), typeof(PGMTerrain), new PropertyMetadata(null));

	public static readonly DependencyProperty SouthRegion3StartProperty = DependencyProperty.Register("SouthRegion3Start", typeof(PGMTerrainXY), typeof(PGMTerrain), new PropertyMetadata(null));

	public static readonly DependencyProperty SouthRegion3EndProperty = DependencyProperty.Register("SouthRegion3End", typeof(PGMTerrainXY), typeof(PGMTerrain), new PropertyMetadata(null));

	public static readonly DependencyProperty EastRegion1StartProperty = DependencyProperty.Register("EastRegion1Start", typeof(PGMTerrainXY), typeof(PGMTerrain), new PropertyMetadata(null));

	public static readonly DependencyProperty EastRegion1EndProperty = DependencyProperty.Register("EastRegion1End", typeof(PGMTerrainXY), typeof(PGMTerrain), new PropertyMetadata(null));

	public static readonly DependencyProperty EastRegion2StartProperty = DependencyProperty.Register("EastRegion2Start", typeof(PGMTerrainXY), typeof(PGMTerrain), new PropertyMetadata(null));

	public static readonly DependencyProperty EastRegion2EndProperty = DependencyProperty.Register("EastRegion2End", typeof(PGMTerrainXY), typeof(PGMTerrain), new PropertyMetadata(null));

	public static readonly DependencyProperty EastRegion3StartProperty = DependencyProperty.Register("EastRegion3Start", typeof(PGMTerrainXY), typeof(PGMTerrain), new PropertyMetadata(null));

	public static readonly DependencyProperty EastRegion3EndProperty = DependencyProperty.Register("EastRegion3End", typeof(PGMTerrainXY), typeof(PGMTerrain), new PropertyMetadata(null));

	public static readonly DependencyProperty WestRegion1StartProperty = DependencyProperty.Register("WestRegion1Start", typeof(PGMTerrainXY), typeof(PGMTerrain), new PropertyMetadata(null));

	public static readonly DependencyProperty WestRegion1EndProperty = DependencyProperty.Register("WestRegion1End", typeof(PGMTerrainXY), typeof(PGMTerrain), new PropertyMetadata(null));

	public static readonly DependencyProperty WestRegion2StartProperty = DependencyProperty.Register("WestRegion2Start", typeof(PGMTerrainXY), typeof(PGMTerrain), new PropertyMetadata(null));

	public static readonly DependencyProperty WestRegion2EndProperty = DependencyProperty.Register("WestRegion2End", typeof(PGMTerrainXY), typeof(PGMTerrain), new PropertyMetadata(null));

	public static readonly DependencyProperty WestRegion3StartProperty = DependencyProperty.Register("WestRegion3Start", typeof(PGMTerrainXY), typeof(PGMTerrain), new PropertyMetadata(null));

	public static readonly DependencyProperty WestRegion3EndProperty = DependencyProperty.Register("WestRegion3End", typeof(PGMTerrainXY), typeof(PGMTerrain), new PropertyMetadata(null));

	public static readonly DependencyProperty TerrainScaleMultiplierProperty = DependencyProperty.Register("TerrainScaleMultiplier", typeof(PGMTerrainXYZ), typeof(PGMTerrain), new PropertyMetadata(null));

	[DataMember]
	[AggregateIniValueEntry("")]
	public int MapSeed
	{
		get
		{
			return (int)GetValue(MapSeedProperty);
		}
		set
		{
			SetValue(MapSeedProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public float LandscapeRadius
	{
		get
		{
			return (float)GetValue(LandscapeRadiusProperty);
		}
		set
		{
			SetValue(LandscapeRadiusProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("", Key = "Water Frequency")]
	public float WaterFrequency
	{
		get
		{
			return (float)GetValue(WaterFrequencyProperty);
		}
		set
		{
			SetValue(WaterFrequencyProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("", Key = "Mountains Frequency")]
	public float MountainsFrequency
	{
		get
		{
			return (float)GetValue(MountainsFrequencyProperty);
		}
		set
		{
			SetValue(MountainsFrequencyProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("", Key = "Mountains Slope")]
	public float MountainsSlope
	{
		get
		{
			return (float)GetValue(MountainsSlopeProperty);
		}
		set
		{
			SetValue(MountainsSlopeProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public float MountainsHeight
	{
		get
		{
			return (float)GetValue(MountainsHeightProperty);
		}
		set
		{
			SetValue(MountainsHeightProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("", Key = "Turbulence Power")]
	public float TurbulencePower
	{
		get
		{
			return (float)GetValue(TurbulencePowerProperty);
		}
		set
		{
			SetValue(TurbulencePowerProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("", Key = "Shore Slope")]
	public float ShoreSlope
	{
		get
		{
			return (float)GetValue(ShoreSlopeProperty);
		}
		set
		{
			SetValue(ShoreSlopeProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public float WaterLevel
	{
		get
		{
			return (float)GetValue(WaterLevelProperty);
		}
		set
		{
			SetValue(WaterLevelProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public float ShoreLineEnd
	{
		get
		{
			return (float)GetValue(ShoreLineEndProperty);
		}
		set
		{
			SetValue(ShoreLineEndProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public float GrassDensity
	{
		get
		{
			return (float)GetValue(GrassDensityProperty);
		}
		set
		{
			SetValue(GrassDensityProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public float JungleGrassDensity
	{
		get
		{
			return (float)GetValue(JungleGrassDensityProperty);
		}
		set
		{
			SetValue(JungleGrassDensityProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public float OceanFloorLevel
	{
		get
		{
			return (float)GetValue(OceanFloorLevelProperty);
		}
		set
		{
			SetValue(OceanFloorLevelProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public float SnowBiomeSize
	{
		get
		{
			return (float)GetValue(SnowBiomeSizeProperty);
		}
		set
		{
			SetValue(SnowBiomeSizeProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("", Key = "RWBiomeSize")]
	public float RedWoodBiomeSize
	{
		get
		{
			return (float)GetValue(RedWoodBiomeSizeProperty);
		}
		set
		{
			SetValue(RedWoodBiomeSizeProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public float MountainBiomeStart
	{
		get
		{
			return (float)GetValue(MountainBiomeStartProperty);
		}
		set
		{
			SetValue(MountainBiomeStartProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public float MountainsTreeDensity
	{
		get
		{
			return (float)GetValue(MountainsTreeDensityProperty);
		}
		set
		{
			SetValue(MountainsTreeDensityProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public float JungleBiomeStart
	{
		get
		{
			return (float)GetValue(JungleBiomeStartProperty);
		}
		set
		{
			SetValue(JungleBiomeStartProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("", Key = "IslandBorderCurveExp")]
	public float IslandBorderCurveExponent
	{
		get
		{
			return (float)GetValue(IslandBorderCurveExponentProperty);
		}
		set
		{
			SetValue(IslandBorderCurveExponentProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("", Key = "MaxSawnPointHeight")]
	public float MaxSpawnPointHeight
	{
		get
		{
			return (float)GetValue(MaxSpawnPointHeightProperty);
		}
		set
		{
			SetValue(MaxSpawnPointHeightProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public float MountainGrassDensity
	{
		get
		{
			return (float)GetValue(MountainGrassDensityProperty);
		}
		set
		{
			SetValue(MountainGrassDensityProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public float SnowMountainGrassDensity
	{
		get
		{
			return (float)GetValue(SnowMountainGrassDensityProperty);
		}
		set
		{
			SetValue(SnowMountainGrassDensityProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public float SnowGrassDensity
	{
		get
		{
			return (float)GetValue(SnowGrassDensityProperty);
		}
		set
		{
			SetValue(SnowGrassDensityProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public float UnderwaterObjectsDensity
	{
		get
		{
			return (float)GetValue(UnderwaterObjectsDensityProperty);
		}
		set
		{
			SetValue(UnderwaterObjectsDensityProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public float SnowMountainsTreeDensity
	{
		get
		{
			return (float)GetValue(SnowMountainsTreeDensityProperty);
		}
		set
		{
			SetValue(SnowMountainsTreeDensityProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public float TreeDensity
	{
		get
		{
			return (float)GetValue(TreeDensityProperty);
		}
		set
		{
			SetValue(TreeDensityProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public float JungleTreeDensity
	{
		get
		{
			return (float)GetValue(JungleTreeDensityProperty);
		}
		set
		{
			SetValue(JungleTreeDensityProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public float RedWoodTreeDensity
	{
		get
		{
			return (float)GetValue(RedWoodTreeDensityProperty);
		}
		set
		{
			SetValue(RedWoodTreeDensityProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public float SnowTreeDensity
	{
		get
		{
			return (float)GetValue(SnowTreeDensityProperty);
		}
		set
		{
			SetValue(SnowTreeDensityProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public float RedwoodGrassDensity
	{
		get
		{
			return (float)GetValue(RedwoodGrassDensityProperty);
		}
		set
		{
			SetValue(RedwoodGrassDensityProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public float ShoreTreeDensity
	{
		get
		{
			return (float)GetValue(ShoreTreeDensityProperty);
		}
		set
		{
			SetValue(ShoreTreeDensityProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public float SnowShoreTreeDensity
	{
		get
		{
			return (float)GetValue(SnowShoreTreeDensityProperty);
		}
		set
		{
			SetValue(SnowShoreTreeDensityProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public float DeepWaterBiomesDepth
	{
		get
		{
			return (float)GetValue(DeepWaterBiomesDepthProperty);
		}
		set
		{
			SetValue(DeepWaterBiomesDepthProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public float InlandWaterObjectsDensity
	{
		get
		{
			return (float)GetValue(InlandWaterObjectsDensityProperty);
		}
		set
		{
			SetValue(InlandWaterObjectsDensityProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public float ShorelineStartOffset
	{
		get
		{
			return (float)GetValue(ShorelineStartOffsetProperty);
		}
		set
		{
			SetValue(ShorelineStartOffsetProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public float ShorelineThickness
	{
		get
		{
			return (float)GetValue(ShorelineThicknessProperty);
		}
		set
		{
			SetValue(ShorelineThicknessProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public float TreesGroundSlopeAccuracy
	{
		get
		{
			return (float)GetValue(TreesGroundSlopeAccuracyProperty);
		}
		set
		{
			SetValue(TreesGroundSlopeAccuracyProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public int ErosionSteps
	{
		get
		{
			return (int)GetValue(ErosionStepsProperty);
		}
		set
		{
			SetValue(ErosionStepsProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public float ErosionStrength
	{
		get
		{
			return (float)GetValue(ErosionStrengthProperty);
		}
		set
		{
			SetValue(ErosionStrengthProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public float DepositionStrength
	{
		get
		{
			return (float)GetValue(DepositionStrengthProperty);
		}
		set
		{
			SetValue(DepositionStrengthProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public float MountainGeneralTreesPercent
	{
		get
		{
			return (float)GetValue(MountainGeneralTreesPercentProperty);
		}
		set
		{
			SetValue(MountainGeneralTreesPercentProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public PGMTerrainXY SnowBiomeLocation
	{
		get
		{
			return (PGMTerrainXY)GetValue(SnowBiomeLocationProperty);
		}
		set
		{
			SetValue(SnowBiomeLocationProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("", Key = "RWForestBiomeLocation")]
	public PGMTerrainXY RedWoodForestBiomeLocation
	{
		get
		{
			return (PGMTerrainXY)GetValue(RedWoodForestBiomeLocationProperty);
		}
		set
		{
			SetValue(RedWoodForestBiomeLocationProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public PGMTerrainXY NorthRegion1Start
	{
		get
		{
			return (PGMTerrainXY)GetValue(NorthRegion1StartProperty);
		}
		set
		{
			SetValue(NorthRegion1StartProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public PGMTerrainXY NorthRegion1End
	{
		get
		{
			return (PGMTerrainXY)GetValue(NorthRegion1EndProperty);
		}
		set
		{
			SetValue(NorthRegion1EndProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public PGMTerrainXY NorthRegion2Start
	{
		get
		{
			return (PGMTerrainXY)GetValue(NorthRegion2StartProperty);
		}
		set
		{
			SetValue(NorthRegion2StartProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public PGMTerrainXY NorthRegion2End
	{
		get
		{
			return (PGMTerrainXY)GetValue(NorthRegion2EndProperty);
		}
		set
		{
			SetValue(NorthRegion2EndProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public PGMTerrainXY NorthRegion3Start
	{
		get
		{
			return (PGMTerrainXY)GetValue(NorthRegion3StartProperty);
		}
		set
		{
			SetValue(NorthRegion3StartProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public PGMTerrainXY NorthRegion3End
	{
		get
		{
			return (PGMTerrainXY)GetValue(NorthRegion3EndProperty);
		}
		set
		{
			SetValue(NorthRegion3EndProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public PGMTerrainXY SouthRegion1Start
	{
		get
		{
			return (PGMTerrainXY)GetValue(SouthRegion1StartProperty);
		}
		set
		{
			SetValue(SouthRegion1StartProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public PGMTerrainXY SouthRegion1End
	{
		get
		{
			return (PGMTerrainXY)GetValue(SouthRegion1EndProperty);
		}
		set
		{
			SetValue(SouthRegion1EndProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public PGMTerrainXY SouthRegion2Start
	{
		get
		{
			return (PGMTerrainXY)GetValue(SouthRegion2StartProperty);
		}
		set
		{
			SetValue(SouthRegion2StartProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public PGMTerrainXY SouthRegion2End
	{
		get
		{
			return (PGMTerrainXY)GetValue(SouthRegion2EndProperty);
		}
		set
		{
			SetValue(SouthRegion2EndProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public PGMTerrainXY SouthRegion3Start
	{
		get
		{
			return (PGMTerrainXY)GetValue(SouthRegion3StartProperty);
		}
		set
		{
			SetValue(SouthRegion3StartProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public PGMTerrainXY SouthRegion3End
	{
		get
		{
			return (PGMTerrainXY)GetValue(SouthRegion3EndProperty);
		}
		set
		{
			SetValue(SouthRegion3EndProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public PGMTerrainXY EastRegion1Start
	{
		get
		{
			return (PGMTerrainXY)GetValue(EastRegion1StartProperty);
		}
		set
		{
			SetValue(EastRegion1StartProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public PGMTerrainXY EastRegion1End
	{
		get
		{
			return (PGMTerrainXY)GetValue(EastRegion1EndProperty);
		}
		set
		{
			SetValue(EastRegion1EndProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public PGMTerrainXY EastRegion2Start
	{
		get
		{
			return (PGMTerrainXY)GetValue(EastRegion2StartProperty);
		}
		set
		{
			SetValue(EastRegion2StartProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public PGMTerrainXY EastRegion2End
	{
		get
		{
			return (PGMTerrainXY)GetValue(EastRegion2EndProperty);
		}
		set
		{
			SetValue(EastRegion2EndProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public PGMTerrainXY EastRegion3Start
	{
		get
		{
			return (PGMTerrainXY)GetValue(EastRegion3StartProperty);
		}
		set
		{
			SetValue(EastRegion3StartProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public PGMTerrainXY EastRegion3End
	{
		get
		{
			return (PGMTerrainXY)GetValue(EastRegion3EndProperty);
		}
		set
		{
			SetValue(EastRegion3EndProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public PGMTerrainXY WestRegion1Start
	{
		get
		{
			return (PGMTerrainXY)GetValue(WestRegion1StartProperty);
		}
		set
		{
			SetValue(WestRegion1StartProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public PGMTerrainXY WestRegion1End
	{
		get
		{
			return (PGMTerrainXY)GetValue(WestRegion1EndProperty);
		}
		set
		{
			SetValue(WestRegion1EndProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public PGMTerrainXY WestRegion2Start
	{
		get
		{
			return (PGMTerrainXY)GetValue(WestRegion2StartProperty);
		}
		set
		{
			SetValue(WestRegion2StartProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public PGMTerrainXY WestRegion2End
	{
		get
		{
			return (PGMTerrainXY)GetValue(WestRegion2EndProperty);
		}
		set
		{
			SetValue(WestRegion2EndProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public PGMTerrainXY WestRegion3Start
	{
		get
		{
			return (PGMTerrainXY)GetValue(WestRegion3StartProperty);
		}
		set
		{
			SetValue(WestRegion3StartProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public PGMTerrainXY WestRegion3End
	{
		get
		{
			return (PGMTerrainXY)GetValue(WestRegion3EndProperty);
		}
		set
		{
			SetValue(WestRegion3EndProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public PGMTerrainXYZ TerrainScaleMultiplier
	{
		get
		{
			return (PGMTerrainXYZ)GetValue(TerrainScaleMultiplierProperty);
		}
		set
		{
			SetValue(TerrainScaleMultiplierProperty, value);
		}
	}

	public PGMTerrain()
	{
		SnowBiomeLocation = new PGMTerrainXY(0.2f, 0.2f);
		RedWoodForestBiomeLocation = new PGMTerrainXY(0.5f, 0.5f);
		NorthRegion1Start = new PGMTerrainXY(0.25f, 0f);
		NorthRegion1End = new PGMTerrainXY(0.416f, 0.5f);
		NorthRegion2Start = new PGMTerrainXY(0.416f, 0f);
		NorthRegion2End = new PGMTerrainXY(0.582f, 0.5f);
		NorthRegion3Start = new PGMTerrainXY(0.582f, 0f);
		NorthRegion3End = new PGMTerrainXY(0.75f, 0f);
		SouthRegion1Start = new PGMTerrainXY(0.25f, 0.5f);
		SouthRegion1End = new PGMTerrainXY(0.416f, 1f);
		SouthRegion2Start = new PGMTerrainXY(0.416f, 0.5f);
		SouthRegion2End = new PGMTerrainXY(0.582f, 1f);
		SouthRegion3Start = new PGMTerrainXY(0.582f, 0.5f);
		SouthRegion3End = new PGMTerrainXY(0.75f, 1f);
		EastRegion1Start = new PGMTerrainXY(0.75f, 0f);
		EastRegion1End = new PGMTerrainXY(1f, 0.333f);
		EastRegion2Start = new PGMTerrainXY(0.75f, 0.333f);
		EastRegion2End = new PGMTerrainXY(1f, 0.666f);
		EastRegion3Start = new PGMTerrainXY(0.75f, 0.666f);
		EastRegion3End = new PGMTerrainXY(1f, 1f);
		WestRegion1Start = new PGMTerrainXY(0f, 0f);
		WestRegion1End = new PGMTerrainXY(0.25f, 0.333f);
		WestRegion2Start = new PGMTerrainXY(0f, 0.333f);
		WestRegion2End = new PGMTerrainXY(0.25f, 0.666f);
		WestRegion3Start = new PGMTerrainXY(0f, 0.666f);
		WestRegion3End = new PGMTerrainXY(0.25f, 1f);
		TerrainScaleMultiplier = new PGMTerrainXYZ(1f, 1f, 1f);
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
		string[] array = value.Split(';');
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
		string value = "";
		foreach (PropertyInfo property in Properties)
		{
			stringBuilder.Append(value);
			AggregateIniValueEntryAttribute aggregateIniValueEntryAttribute = property.GetCustomAttributes(typeof(AggregateIniValueEntryAttribute), inherit: false).OfType<AggregateIniValueEntryAttribute>().FirstOrDefault();
			string text = (string.IsNullOrWhiteSpace(aggregateIniValueEntryAttribute?.Key) ? property.Name : aggregateIniValueEntryAttribute.Key);
			string propertyValue = StringUtils.GetPropertyValue(property.GetValue(this), property);
			stringBuilder.Append(text + "=" + propertyValue);
			value = ';'.ToString();
		}
		return stringBuilder.ToString();
	}
}
