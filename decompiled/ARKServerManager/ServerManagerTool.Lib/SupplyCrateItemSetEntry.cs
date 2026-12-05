using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.Serialization;
using System.Windows;
using ServerManagerTool.Common.Attibutes;
using ServerManagerTool.Common.Model;
using ServerManagerTool.Lib.ViewModel;

namespace ServerManagerTool.Lib;

[DataContract]
public class SupplyCrateItemSetEntry : AggregateIniValue
{
	public static readonly DependencyProperty ItemEntryNameProperty = DependencyProperty.Register("ItemEntryName", typeof(string), typeof(SupplyCrateItemSetEntry), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty EntryWeightProperty = DependencyProperty.Register("EntryWeight", typeof(float), typeof(SupplyCrateItemSetEntry), new PropertyMetadata(1f));

	public static readonly DependencyProperty MinQuantityProperty = DependencyProperty.Register("MinQuantity", typeof(float), typeof(SupplyCrateItemSetEntry), new PropertyMetadata(1f));

	public static readonly DependencyProperty MaxQuantityProperty = DependencyProperty.Register("MaxQuantity", typeof(float), typeof(SupplyCrateItemSetEntry), new PropertyMetadata(1f));

	public static readonly DependencyProperty MinQualityProperty = DependencyProperty.Register("MinQuality", typeof(float), typeof(SupplyCrateItemSetEntry), new PropertyMetadata(1f));

	public static readonly DependencyProperty MaxQualityProperty = DependencyProperty.Register("MaxQuality", typeof(float), typeof(SupplyCrateItemSetEntry), new PropertyMetadata(1f));

	public static readonly DependencyProperty ForceBlueprintProperty = DependencyProperty.Register("ForceBlueprint", typeof(bool), typeof(SupplyCrateItemSetEntry), new PropertyMetadata(false));

	public static readonly DependencyProperty ChanceToBeBlueprintOverrideProperty = DependencyProperty.Register("ChanceToBeBlueprintOverride", typeof(float), typeof(SupplyCrateItemSetEntry), new PropertyMetadata(0f));

	public static readonly DependencyProperty ItemClassStringsProperty = DependencyProperty.Register("ItemClassStrings", typeof(StringIniValueList), typeof(SupplyCrateItemSetEntry), new PropertyMetadata(null));

	public static readonly DependencyProperty ItemsWeightsProperty = DependencyProperty.Register("ItemsWeights", typeof(FloatIniValueList), typeof(SupplyCrateItemSetEntry), new PropertyMetadata(null));

	public static readonly DependencyProperty ItemsProperty = DependencyProperty.Register("Items", typeof(ObservableCollection<SupplyCrateItemEntrySettings>), typeof(SupplyCrateItemSetEntry), new PropertyMetadata(null));

	public static readonly DependencyProperty ValidStatusProperty = DependencyProperty.Register("ValidStatus", typeof(string), typeof(SupplyCrateItemSetEntry), new PropertyMetadata("N"));

	[DataMember]
	[AggregateIniValueEntry("", ExcludeIfEmpty = true)]
	public string ItemEntryName
	{
		get
		{
			return (string)GetValue(ItemEntryNameProperty);
		}
		set
		{
			SetValue(ItemEntryNameProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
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
	[AggregateIniValueEntry("")]
	public float MinQuantity
	{
		get
		{
			return (float)GetValue(MinQuantityProperty);
		}
		set
		{
			SetValue(MinQuantityProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public float MaxQuantity
	{
		get
		{
			return (float)GetValue(MaxQuantityProperty);
		}
		set
		{
			SetValue(MaxQuantityProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public float MinQuality
	{
		get
		{
			return (float)GetValue(MinQualityProperty);
		}
		set
		{
			SetValue(MinQualityProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public float MaxQuality
	{
		get
		{
			return (float)GetValue(MaxQualityProperty);
		}
		set
		{
			SetValue(MaxQualityProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("", Key = "bForceBlueprint")]
	public bool ForceBlueprint
	{
		get
		{
			return (bool)GetValue(ForceBlueprintProperty);
		}
		set
		{
			SetValue(ForceBlueprintProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public float ChanceToBeBlueprintOverride
	{
		get
		{
			return (float)GetValue(ChanceToBeBlueprintOverrideProperty);
		}
		set
		{
			SetValue(ChanceToBeBlueprintOverrideProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("", ValueWithinBrackets = true)]
	public StringIniValueList ItemClassStrings
	{
		get
		{
			return (StringIniValueList)GetValue(ItemClassStringsProperty);
		}
		set
		{
			SetValue(ItemClassStringsProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("", ValueWithinBrackets = true)]
	public FloatIniValueList ItemsWeights
	{
		get
		{
			return (FloatIniValueList)GetValue(ItemsWeightsProperty);
		}
		set
		{
			SetValue(ItemsWeightsProperty, value);
		}
	}

	public ObservableCollection<SupplyCrateItemEntrySettings> Items
	{
		get
		{
			return (ObservableCollection<SupplyCrateItemEntrySettings>)GetValue(ItemsProperty);
		}
		set
		{
			SetValue(ItemsProperty, value);
		}
	}

	public string DisplayNameFull => ItemEntryName;

	public float ChanceToBeBlueprint
	{
		get
		{
			if (!ForceBlueprint)
			{
				return ChanceToBeBlueprintOverride;
			}
			return 1f;
		}
	}

	public bool IsModelValid
	{
		get
		{
			if (ItemClassStrings.Count > 0)
			{
				return ItemClassStrings.Count == ItemsWeights.Count;
			}
			return false;
		}
	}

	public bool IsViewValid => (Items?.Count ?? 0) > 0;

	public string ValidStatus
	{
		get
		{
			return (string)GetValue(ValidStatusProperty);
		}
		set
		{
			SetValue(ValidStatusProperty, value);
		}
	}

	public SupplyCrateItemSetEntry()
	{
		ItemClassStrings = new StringIniValueList(null, null);
		ItemsWeights = new FloatIniValueList(null, null);
		Items = new ObservableCollection<SupplyCrateItemEntrySettings>();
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
		base.FromComplexINIValue(value);
	}

	public override string ToINIValue()
	{
		return base.ToComplexINIValue(resultWithinBrackets: false);
	}

	public void Update(bool recursive = true)
	{
		if (recursive && Items != null)
		{
			foreach (SupplyCrateItemEntrySettings item in Items)
			{
				item.Update();
			}
		}
		ValidStatus = ((!IsViewValid) ? "N" : (Items.Any((SupplyCrateItemEntrySettings i) => i.ValidStatus == "N") ? "N" : (Items.Any((SupplyCrateItemEntrySettings i) => i.ValidStatus == "W") ? "W" : "Y")));
	}
}
