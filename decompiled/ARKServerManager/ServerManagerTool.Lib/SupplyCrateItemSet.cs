using System.Linq;
using System.Runtime.Serialization;
using System.Windows;
using ServerManagerTool.Common.Attibutes;
using ServerManagerTool.Common.Model;

namespace ServerManagerTool.Lib;

[DataContract]
public class SupplyCrateItemSet : AggregateIniValue
{
	public static readonly DependencyProperty SetNameProperty = DependencyProperty.Register("SetName", typeof(string), typeof(SupplyCrateItemSet), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty MinNumItemsProperty = DependencyProperty.Register("MinNumItems", typeof(float), typeof(SupplyCrateItemSet), new PropertyMetadata(1f));

	public static readonly DependencyProperty MaxNumItemsProperty = DependencyProperty.Register("MaxNumItems", typeof(float), typeof(SupplyCrateItemSet), new PropertyMetadata(1f));

	public static readonly DependencyProperty NumItemsPowerProperty = DependencyProperty.Register("NumItemsPower", typeof(float), typeof(SupplyCrateItemSet), new PropertyMetadata(1f));

	public static readonly DependencyProperty SetWeightProperty = DependencyProperty.Register("SetWeight", typeof(float), typeof(SupplyCrateItemSet), new PropertyMetadata(1f));

	public static readonly DependencyProperty ItemsRandomWithoutReplacementProperty = DependencyProperty.Register("ItemsRandomWithoutReplacement", typeof(bool), typeof(SupplyCrateItemSet), new PropertyMetadata(true));

	public static readonly DependencyProperty ItemEntriesProperty = DependencyProperty.Register("ItemEntries", typeof(AggregateIniValueList<SupplyCrateItemSetEntry>), typeof(SupplyCrateItemSet), new PropertyMetadata(null));

	public static readonly DependencyProperty ValidStatusProperty = DependencyProperty.Register("ValidStatus", typeof(string), typeof(SupplyCrateItemSet), new PropertyMetadata("N"));

	[DataMember]
	[AggregateIniValueEntry("", ExcludeIfEmpty = true)]
	public string SetName
	{
		get
		{
			return (string)GetValue(SetNameProperty);
		}
		set
		{
			SetValue(SetNameProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public float MinNumItems
	{
		get
		{
			return (float)GetValue(MinNumItemsProperty);
		}
		set
		{
			SetValue(MinNumItemsProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public float MaxNumItems
	{
		get
		{
			return (float)GetValue(MaxNumItemsProperty);
		}
		set
		{
			SetValue(MaxNumItemsProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public float NumItemsPower
	{
		get
		{
			return (float)GetValue(NumItemsPowerProperty);
		}
		set
		{
			SetValue(NumItemsPowerProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public float SetWeight
	{
		get
		{
			return (float)GetValue(SetWeightProperty);
		}
		set
		{
			SetValue(SetWeightProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("", Key = "bItemsRandomWithoutReplacement")]
	public bool ItemsRandomWithoutReplacement
	{
		get
		{
			return (bool)GetValue(ItemsRandomWithoutReplacementProperty);
		}
		set
		{
			SetValue(ItemsRandomWithoutReplacementProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("", ValueWithinBrackets = true, ListValueWithinBrackets = true)]
	public AggregateIniValueList<SupplyCrateItemSetEntry> ItemEntries
	{
		get
		{
			return (AggregateIniValueList<SupplyCrateItemSetEntry>)GetValue(ItemEntriesProperty);
		}
		set
		{
			SetValue(ItemEntriesProperty, value);
		}
	}

	public string DisplayNameFull => SetName;

	public bool IsViewValid => (ItemEntries?.Count ?? 0) > 0;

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

	public SupplyCrateItemSet()
	{
		ItemEntries = new AggregateIniValueList<SupplyCrateItemSetEntry>(null, null);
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
		if (recursive && ItemEntries != null)
		{
			foreach (SupplyCrateItemSetEntry itemEntry in ItemEntries)
			{
				itemEntry.Update(recursive);
			}
		}
		ValidStatus = ((!IsViewValid) ? "N" : (ItemEntries.Any((SupplyCrateItemSetEntry i) => i.ValidStatus == "N") ? "N" : (ItemEntries.Any((SupplyCrateItemSetEntry i) => i.ValidStatus == "W") ? "W" : "Y")));
	}
}
