using System.Windows;

namespace ServerManagerTool.Lib.ViewModel;

public class NPCSpawnEntrySettings : DependencyObject
{
	public static readonly DependencyProperty AnEntryNameProperty = DependencyProperty.Register("AnEntryName", typeof(string), typeof(NPCSpawnEntrySettings), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty NPCClassStringProperty = DependencyProperty.Register("NPCClassString", typeof(string), typeof(NPCSpawnEntrySettings), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty EntryWeightProperty = DependencyProperty.Register("EntryWeight", typeof(float), typeof(NPCSpawnEntrySettings), new PropertyMetadata(1f));

	public static readonly DependencyProperty MaxPercentageOfDesiredNumToAllowProperty = DependencyProperty.Register("MaxPercentageOfDesiredNumToAllow", typeof(float), typeof(NPCSpawnEntrySettings), new PropertyMetadata(1f));

	public static readonly DependencyProperty ValidStatusProperty = DependencyProperty.Register("ValidStatus", typeof(string), typeof(NPCSpawnEntrySettings), new PropertyMetadata("N"));

	public string AnEntryName
	{
		get
		{
			return (string)GetValue(AnEntryNameProperty);
		}
		set
		{
			SetValue(AnEntryNameProperty, value);
		}
	}

	public string NPCClassString
	{
		get
		{
			return (string)GetValue(NPCClassStringProperty);
		}
		set
		{
			SetValue(NPCClassStringProperty, value);
		}
	}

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

	public float MaxPercentageOfDesiredNumToAllow
	{
		get
		{
			return (float)GetValue(MaxPercentageOfDesiredNumToAllowProperty);
		}
		set
		{
			SetValue(MaxPercentageOfDesiredNumToAllowProperty, value);
		}
	}

	public string DisplayName => GameData.FriendlyCreatureNameForClass(NPCClassString);

	public bool IsValid => !string.IsNullOrWhiteSpace(NPCClassString);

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
		ValidStatus = ((!IsValid) ? "N" : (GameData.HasCreatureForClass(NPCClassString) ? "Y" : "W"));
	}
}
