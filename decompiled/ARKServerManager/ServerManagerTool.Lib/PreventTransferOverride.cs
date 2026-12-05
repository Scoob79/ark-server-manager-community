using System.Runtime.Serialization;
using System.Windows;
using ServerManagerTool.Common.Attibutes;
using ServerManagerTool.Common.Model;

namespace ServerManagerTool.Lib;

[DataContract]
public class PreventTransferOverride : AggregateIniValue
{
	public static readonly DependencyProperty DinoClassStringProperty = DependencyProperty.Register("DinoClassString", typeof(string), typeof(PreventTransferOverride), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty ValidStatusProperty = DependencyProperty.Register("ValidStatus", typeof(string), typeof(PreventTransferOverride), new PropertyMetadata("N"));

	[DataMember]
	[AggregateIniValueEntry("", QuotedString = false, ExcludePropertyName = true)]
	public string DinoClassString
	{
		get
		{
			return (string)GetValue(DinoClassStringProperty);
		}
		set
		{
			SetValue(DinoClassStringProperty, value);
		}
	}

	public string DisplayName => GameData.FriendlyItemNameForClass(DinoClassString);

	public bool IsValid => !string.IsNullOrWhiteSpace(DinoClassString);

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
		string dinoClassString = value.Split(new char[1] { '=' }, 2)[1].Trim(' ');
		DinoClassString = dinoClassString;
	}

	public override string ToINIValue()
	{
		return base.ToComplexINIValue(resultWithinBrackets: false);
	}

	public override bool ShouldSave()
	{
		return IsValid;
	}

	public void Update()
	{
		ValidStatus = ((!IsValid) ? "N" : (GameData.HasCreatureForClass(DinoClassString) ? "Y" : "W"));
	}
}
