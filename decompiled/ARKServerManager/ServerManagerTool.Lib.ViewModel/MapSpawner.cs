using System.Reflection;
using System.Windows;

namespace ServerManagerTool.Lib.ViewModel;

public class MapSpawner : DependencyObject
{
	public static readonly DependencyProperty ClassNameProperty = DependencyProperty.Register("ClassName", typeof(string), typeof(MapSpawner), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty ModProperty = DependencyProperty.Register("Mod", typeof(string), typeof(MapSpawner), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty KnownSpawnerProperty = DependencyProperty.Register("KnownSpawner", typeof(bool), typeof(MapSpawner), new PropertyMetadata(false));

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

	public bool KnownSpawner
	{
		get
		{
			return (bool)GetValue(KnownSpawnerProperty);
		}
		set
		{
			SetValue(KnownSpawnerProperty, value);
		}
	}

	public string DisplayName => GameData.FriendlyMapSpawnerNameForClass(ClassName);

	public string DisplayMod => GameData.FriendlyNameForClass("Mod_" + Mod, returnNullIfNotFound: true) ?? Mod;

	public MapSpawner Duplicate()
	{
		PropertyInfo[] properties = GetType().GetProperties();
		MapSpawner mapSpawner = new MapSpawner();
		PropertyInfo[] array = properties;
		foreach (PropertyInfo propertyInfo in array)
		{
			if (propertyInfo.CanWrite)
			{
				propertyInfo.SetValue(mapSpawner, propertyInfo.GetValue(this));
			}
		}
		return mapSpawner;
	}
}
