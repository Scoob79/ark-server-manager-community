using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using ServerManagerTool.Common.Interfaces;

namespace ServerManagerTool.Common.Model;

public class CustomSection : DependencyObject, IIniValuesCollection, IEnumerable<CustomItem>, IEnumerable
{
	public static readonly DependencyProperty IsDeletedProperty = DependencyProperty.Register("IsDeleted", typeof(bool), typeof(CustomSection), new PropertyMetadata(false));

	public static readonly DependencyProperty IsEnabledProperty = DependencyProperty.Register("IsEnabled", typeof(bool), typeof(CustomSection), new PropertyMetadata(false));

	public static readonly DependencyProperty SectionItemsProperty = DependencyProperty.Register("SectionItems", typeof(ObservableCollection<CustomItem>), typeof(CustomSection), new PropertyMetadata(null));

	public static readonly DependencyProperty SectionNameProperty = DependencyProperty.Register("SectionName", typeof(string), typeof(CustomSection), new PropertyMetadata(string.Empty));

	public bool IsDeleted
	{
		get
		{
			return (bool)GetValue(IsDeletedProperty);
		}
		set
		{
			SetValue(IsDeletedProperty, value);
		}
	}

	public bool IsEnabled
	{
		get
		{
			return (bool)GetValue(IsEnabledProperty);
		}
		set
		{
			SetValue(IsEnabledProperty, value);
		}
	}

	public ObservableCollection<CustomItem> SectionItems
	{
		get
		{
			return (ObservableCollection<CustomItem>)GetValue(SectionItemsProperty);
		}
		set
		{
			SetValue(SectionItemsProperty, value);
		}
	}

	public string SectionName
	{
		get
		{
			return (string)GetValue(SectionNameProperty);
		}
		set
		{
			SetValue(SectionNameProperty, value);
		}
	}

	public bool IsArray => false;

	public string IniCollectionKey => SectionName;

	public CustomSection()
	{
		SectionItems = new ObservableCollection<CustomItem>();
		Update();
	}

	public void Add(string itemKey, string itemValue)
	{
		CustomItem customItem = new CustomItem();
		customItem.ItemKey = itemKey;
		customItem.ItemValue = itemValue;
		SectionItems.Add(customItem);
		Update();
	}

	public void AddRange(IEnumerable<CustomItem> values)
	{
		foreach (CustomItem value in values)
		{
			SectionItems.Add(value);
		}
		Update();
	}

	public void Clear()
	{
		SectionItems.Clear();
	}

	public void FromIniValues(IEnumerable<string> values)
	{
		AddRange(values.Select((string v) => CustomItem.FromINIValue(v)));
	}

	public IEnumerator<CustomItem> GetEnumerator()
	{
		return SectionItems.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return SectionItems.GetEnumerator();
	}

	public bool Remove(CustomItem item)
	{
		return SectionItems.Remove(item);
	}

	public IEnumerable<string> ToIniValues()
	{
		List<string> list = new List<string>();
		list.AddRange(from i in SectionItems
			select i.ToINIValue() into i
			where i != null
			select i);
		return list;
	}

	public override string ToString()
	{
		return $"{SectionName}; Count={SectionItems.Count}";
	}

	public void Update()
	{
		IsEnabled = !IsDeleted && SectionItems.Count != 0;
	}
}
