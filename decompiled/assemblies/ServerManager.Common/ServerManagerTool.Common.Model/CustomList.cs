using System;
using System.Collections.Generic;
using System.Linq;
using ServerManagerTool.Common.Interfaces;

namespace ServerManagerTool.Common.Model;

public class CustomList : SortableObservableCollection<CustomSection>, IIniSectionCollection
{
	public IIniValuesCollection[] Sections => this.ToArray();

	public void Add(string sectionName, IEnumerable<string> values)
	{
		Add(sectionName, values, clearExisting: true);
	}

	public void Add(string sectionName, IEnumerable<string> values, bool clearExisting)
	{
		CustomSection customSection = base.Items.FirstOrDefault((CustomSection s) => s.SectionName.Equals(sectionName, StringComparison.OrdinalIgnoreCase) && !s.IsDeleted);
		if (customSection == null)
		{
			customSection = new CustomSection();
			customSection.SectionName = sectionName;
			Add(customSection);
		}
		if (clearExisting)
		{
			customSection.Clear();
		}
		customSection.FromIniValues(values);
	}

	public new void Clear()
	{
		using (IEnumerator<CustomSection> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				enumerator.Current.IsDeleted = true;
			}
		}
		Update();
	}

	public new void Remove(CustomSection item)
	{
		if (item != null)
		{
			item.IsDeleted = true;
		}
		Update();
	}

	public override string ToString()
	{
		return $"Count={base.Count}";
	}

	public void Update()
	{
		using (IEnumerator<CustomSection> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				enumerator.Current.Update();
			}
		}
		Sort((CustomSection s) => s.SectionName);
	}
}
