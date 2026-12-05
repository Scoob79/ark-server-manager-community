using System.Windows;

namespace ServerManagerTool.Lib.ViewModel;

public class SupplyCrateItemEntrySettings : DependencyObject
{
	public static readonly DependencyProperty ItemClassStringProperty = DependencyProperty.Register("ItemClassString", typeof(string), typeof(SupplyCrateItemEntrySettings), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty ItemWeightProperty = DependencyProperty.Register("ItemWeight", typeof(float), typeof(SupplyCrateItemEntrySettings), new PropertyMetadata(1f));

	public static readonly DependencyProperty ValidStatusProperty = DependencyProperty.Register("ValidStatus", typeof(string), typeof(SupplyCrateItemEntrySettings), new PropertyMetadata("N"));

	public string ItemClassString
	{
		get
		{
			return (string)GetValue(ItemClassStringProperty);
		}
		set
		{
			SetValue(ItemClassStringProperty, value);
		}
	}

	public float ItemWeight
	{
		get
		{
			return (float)GetValue(ItemWeightProperty);
		}
		set
		{
			SetValue(ItemWeightProperty, value);
		}
	}

	public string DisplayName => GameData.FriendlyItemNameForClass(ItemClassString);

	public string DisplayNameFull
	{
		get
		{
			string text = GameData.FriendlyItemModNameForClass(ItemClassString);
			return (string.IsNullOrWhiteSpace(text) ? string.Empty : ("(" + text + ") ")) + DisplayName;
		}
	}

	public bool IsViewValid => !string.IsNullOrWhiteSpace(ItemClassString);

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

	public void Update()
	{
		ValidStatus = ((!IsViewValid) ? "N" : (GameData.HasItemForClass(ItemClassString) ? "Y" : "W"));
	}
}
