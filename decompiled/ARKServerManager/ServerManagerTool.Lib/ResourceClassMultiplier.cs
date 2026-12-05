using System.Runtime.Serialization;
using System.Windows;

namespace ServerManagerTool.Lib;

[DataContract]
public class ResourceClassMultiplier : ClassMultiplier
{
	public static readonly DependencyProperty ModProperty = DependencyProperty.Register("Mod", typeof(string), typeof(ResourceClassMultiplier), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty KnownResourceProperty = DependencyProperty.Register("KnownResource", typeof(bool), typeof(ResourceClassMultiplier), new PropertyMetadata(false));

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

	public bool KnownResource
	{
		get
		{
			return (bool)GetValue(KnownResourceProperty);
		}
		set
		{
			SetValue(KnownResourceProperty, value);
		}
	}

	public override string DisplayName => GameData.FriendlyResourceNameForClass(base.ClassName);

	public string DisplayMod => GameData.FriendlyNameForClass("Mod_" + Mod, returnNullIfNotFound: true) ?? Mod;

	public new static ResourceClassMultiplier FromINIValue(string iniValue)
	{
		ResourceClassMultiplier resourceClassMultiplier = new ResourceClassMultiplier();
		resourceClassMultiplier.InitializeFromINIValue(iniValue);
		return resourceClassMultiplier;
	}

	public override string GetSortKey()
	{
		return DisplayName + "|Mod";
	}

	public override void InitializeFromINIValue(string value)
	{
		base.InitializeFromINIValue(value);
		if (!KnownResource)
		{
			Mod = "Unknown";
		}
	}

	public override bool ShouldSave()
	{
		if (!KnownResource)
		{
			return true;
		}
		ResourceClassMultiplier resourceMultiplierForClass = GameData.GetResourceMultiplierForClass(base.ClassName);
		if (resourceMultiplierForClass == null)
		{
			return true;
		}
		return !resourceMultiplierForClass.Multiplier.Equals(base.Multiplier);
	}
}
