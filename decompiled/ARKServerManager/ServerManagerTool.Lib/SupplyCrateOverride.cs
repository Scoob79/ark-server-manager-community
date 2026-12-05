using System.Linq;
using System.Runtime.Serialization;
using System.Windows;
using ServerManagerTool.Common.Attibutes;
using ServerManagerTool.Common.Model;

namespace ServerManagerTool.Lib;

[DataContract]
public class SupplyCrateOverride : AggregateIniValue
{
	public static readonly DependencyProperty SupplyCrateClassStringProperty = DependencyProperty.Register("SupplyCrateClassString", typeof(string), typeof(SupplyCrateOverride), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty MinItemSetsProperty = DependencyProperty.Register("MinItemSets", typeof(float), typeof(SupplyCrateOverride), new PropertyMetadata(1f));

	public static readonly DependencyProperty MaxItemSetsProperty = DependencyProperty.Register("MaxItemSets", typeof(float), typeof(SupplyCrateOverride), new PropertyMetadata(1f));

	public static readonly DependencyProperty NumItemSetsPowerProperty = DependencyProperty.Register("NumItemSetsPower", typeof(float), typeof(SupplyCrateOverride), new PropertyMetadata(1f));

	public static readonly DependencyProperty SetsRandomWithoutReplacementProperty = DependencyProperty.Register("SetsRandomWithoutReplacement", typeof(bool), typeof(SupplyCrateOverride), new PropertyMetadata(true));

	public static readonly DependencyProperty AppendItemSetsProperty = DependencyProperty.Register("AppendItemSets", typeof(bool), typeof(SupplyCrateOverride), new PropertyMetadata(false));

	public static readonly DependencyProperty AppendPreventIncreasingMinMaxItemSetsProperty = DependencyProperty.Register("AppendPreventIncreasingMinMaxItemSets", typeof(bool), typeof(SupplyCrateOverride), new PropertyMetadata(false));

	public static readonly DependencyProperty ItemSetsProperty = DependencyProperty.Register("ItemSets", typeof(AggregateIniValueList<SupplyCrateItemSet>), typeof(SupplyCrateOverride), new PropertyMetadata(null));

	public static readonly DependencyProperty ValidStatusProperty = DependencyProperty.Register("ValidStatus", typeof(string), typeof(SupplyCrateOverride), new PropertyMetadata("N"));

	[DataMember]
	[AggregateIniValueEntry("")]
	public string SupplyCrateClassString
	{
		get
		{
			return (string)GetValue(SupplyCrateClassStringProperty);
		}
		set
		{
			SetValue(SupplyCrateClassStringProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public float MinItemSets
	{
		get
		{
			return (float)GetValue(MinItemSetsProperty);
		}
		set
		{
			SetValue(MinItemSetsProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public float MaxItemSets
	{
		get
		{
			return (float)GetValue(MaxItemSetsProperty);
		}
		set
		{
			SetValue(MaxItemSetsProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("")]
	public float NumItemSetsPower
	{
		get
		{
			return (float)GetValue(NumItemSetsPowerProperty);
		}
		set
		{
			SetValue(NumItemSetsPowerProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("", Key = "bSetsRandomWithoutReplacement")]
	public bool SetsRandomWithoutReplacement
	{
		get
		{
			return (bool)GetValue(SetsRandomWithoutReplacementProperty);
		}
		set
		{
			SetValue(SetsRandomWithoutReplacementProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("", Key = "bAppendItemSets", ExcludeIfFalse = true)]
	public bool AppendItemSets
	{
		get
		{
			return (bool)GetValue(AppendItemSetsProperty);
		}
		set
		{
			SetValue(AppendItemSetsProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("", Key = "bAppendPreventIncreasingMinMaxItemSets", ExcludeIfFalse = true)]
	public bool AppendPreventIncreasingMinMaxItemSets
	{
		get
		{
			return (bool)GetValue(AppendPreventIncreasingMinMaxItemSetsProperty);
		}
		set
		{
			SetValue(AppendPreventIncreasingMinMaxItemSetsProperty, value);
		}
	}

	[DataMember]
	[AggregateIniValueEntry("", ValueWithinBrackets = true, ListValueWithinBrackets = true, BracketsAroundValueDelimiter = 2)]
	public AggregateIniValueList<SupplyCrateItemSet> ItemSets
	{
		get
		{
			return (AggregateIniValueList<SupplyCrateItemSet>)GetValue(ItemSetsProperty);
		}
		set
		{
			SetValue(ItemSetsProperty, value);
		}
	}

	public string DisplayName => GameData.FriendlySupplyCrateNameForClass(SupplyCrateClassString);

	public string DisplayNameFull
	{
		get
		{
			string text = GameData.FriendlySupplyCrateModNameForClass(SupplyCrateClassString);
			return (string.IsNullOrWhiteSpace(text) ? string.Empty : ("(" + text + ") ")) + DisplayName;
		}
	}

	public bool IsViewValid
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(SupplyCrateClassString))
			{
				return (ItemSets?.Count ?? 0) > 0;
			}
			return false;
		}
	}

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

	public SupplyCrateOverride()
	{
		ItemSets = new AggregateIniValueList<SupplyCrateItemSet>(null, null);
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
			Update();
			return;
		}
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

	public override string ToINIValue()
	{
		return base.ToComplexINIValue(resultWithinBrackets: true);
	}

	public void Update(bool recursive = true)
	{
		if (recursive && ItemSets != null)
		{
			foreach (SupplyCrateItemSet itemSet in ItemSets)
			{
				itemSet.Update(recursive);
			}
		}
		ValidStatus = ((!IsViewValid) ? "N" : (ItemSets.Any((SupplyCrateItemSet i) => i.ValidStatus == "N") ? "N" : (ItemSets.Any((SupplyCrateItemSet i) => i.ValidStatus == "W") ? "W" : (GameData.HasSupplyCrateForClass(SupplyCrateClassString) ? "Y" : "W"))));
	}
}
