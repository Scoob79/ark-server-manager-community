using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using ServerManagerTool.Common.Interfaces;

namespace ServerManagerTool.Common.Model;

public abstract class IniValueList<T> : SortableObservableCollection<T>, IIniValuesCollection
{
	private bool _isEnabled;

	public Func<T, string> ToIniValue { get; }

	public Func<string, T> FromIniValue { get; }

	protected Func<IEnumerable<T>> ResetFunc { get; }

	public Func<T, T, bool> EquivalencyFunc { get; private set; }

	protected Func<T, object> SortKeySelectorFunc { get; }

	public bool IsEnabled
	{
		get
		{
			return _isEnabled;
		}
		set
		{
			_isEnabled = value;
			OnPropertyChanged(new PropertyChangedEventArgs("IsEnabled"));
		}
	}

	public abstract bool IsArray { get; }

	public string IniCollectionKey { get; }

	protected IniValueList(string aggregateValueName, Func<IEnumerable<T>> resetFunc, Func<T, T, bool> equivalencyFunc, Func<T, object> sortKeySelectorFunc, Func<T, string> toIniValue, Func<string, T> fromIniValue)
	{
		ToIniValue = toIniValue;
		FromIniValue = fromIniValue;
		ResetFunc = resetFunc;
		EquivalencyFunc = equivalencyFunc;
		SortKeySelectorFunc = sortKeySelectorFunc;
		IniCollectionKey = aggregateValueName;
		Reset();
		IsEnabled = false;
	}

	public void AddRange(IEnumerable<T> values)
	{
		foreach (T value in values)
		{
			Add(value);
		}
	}

	public virtual void FromIniValues(IEnumerable<string> values)
	{
		Clear();
		if (IsArray)
		{
			List<T> list = new List<T>();
			if (ResetFunc != null)
			{
				list.AddRange(ResetFunc());
			}
			foreach (string value in values)
			{
				int num = value.IndexOf('[');
				int num2 = value.IndexOf(']');
				if (num < num2 && int.TryParse(value.Substring(num + 1, num2 - num - 1), out var result) && result < list.Count)
				{
					list[result] = FromIniValue(value.Substring(value.IndexOf('=') + 1).Trim());
					IsEnabled = true;
				}
			}
			AddRange(list);
			return;
		}
		AddRange(values.Select((string v) => v.Substring(v.IndexOf('=') + 1)).Select(FromIniValue));
		IsEnabled = base.Count != 0;
		if (ResetFunc == null)
		{
			return;
		}
		AddRange(from r in ResetFunc()
			where !this.Any((T v) => EquivalencyFunc(v, r))
			select r);
		Sort(SortKeySelectorFunc);
	}

	public virtual IEnumerable<string> ToIniValues()
	{
		List<string> list = new List<string>();
		if (IsArray)
		{
			for (int i = 0; i < base.Count; i++)
			{
				if (string.IsNullOrWhiteSpace(IniCollectionKey))
				{
					list.Add(ToIniValue(base[i]));
				}
				else
				{
					list.Add($"{IniCollectionKey}[{i}]={ToIniValue(base[i])}");
				}
			}
		}
		else if (string.IsNullOrWhiteSpace(IniCollectionKey))
		{
			list.AddRange(this.Select((T d) => ToIniValue(d)));
		}
		else
		{
			list.AddRange(this.Select((T d) => IniCollectionKey + "=" + ToIniValue(d)));
		}
		return list;
	}

	public void Reset()
	{
		Clear();
		if (ResetFunc != null)
		{
			AddRange(ResetFunc());
		}
	}
}
