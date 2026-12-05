using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace ServerManagerTool.Common.Model;

public class SortableObservableCollection<T> : ObservableCollection<T>
{
	public SortableObservableCollection()
	{
	}

	public SortableObservableCollection(List<T> list)
		: base(list)
	{
	}

	public SortableObservableCollection(IEnumerable<T> collection)
		: base(collection)
	{
	}

	public void Sort<TKey>(Func<T, TKey> keySelector)
	{
		InternalSort(base.Items.OrderBy(keySelector));
	}

	public void Sort<TKey>(Func<T, TKey> keySelector, IComparer<TKey> comparer)
	{
		InternalSort(base.Items.OrderBy(keySelector, comparer));
	}

	public void SortDescending<TKey>(Func<T, TKey> keySelector)
	{
		InternalSort(base.Items.OrderByDescending(keySelector));
	}

	public void SortDescending<TKey>(Func<T, TKey> keySelector, IComparer<TKey> comparer)
	{
		InternalSort(base.Items.OrderByDescending(keySelector, comparer));
	}

	private void InternalSort(IEnumerable<T> sortedItems)
	{
		List<T> list = sortedItems.ToList();
		foreach (T item in list)
		{
			Move(IndexOf(item), list.IndexOf(item));
		}
	}
}
