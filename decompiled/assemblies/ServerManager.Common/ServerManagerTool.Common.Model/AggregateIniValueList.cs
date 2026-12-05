using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using ServerManagerTool.Common.Interfaces;

namespace ServerManagerTool.Common.Model;

public class AggregateIniValueList<T> : SortableObservableCollection<T>, IIniValuesCollection where T : AggregateIniValue, new()
{
	protected readonly Func<IEnumerable<T>> _resetFunc;

	private bool _isEnabled;

	public string IniCollectionKey { get; }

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

	public bool IsArray => false;

	public AggregateIniValueList(string aggregateValueName, Func<IEnumerable<T>> resetFunc)
	{
		IniCollectionKey = aggregateValueName;
		_resetFunc = resetFunc;
	}

	public void AddRange(IEnumerable<T> values)
	{
		if (values == null)
		{
			return;
		}
		foreach (T value in values)
		{
			T val = this.FirstOrDefault((T i) => i.IsEquivalent(value));
			if (val == null)
			{
				Add(value);
			}
			else
			{
				val.Update(value);
			}
		}
		Sort<object>(AggregateIniValue.SortKeySelector);
	}

	public virtual void Reset()
	{
		Clear();
		if (_resetFunc != null)
		{
			AddRange(_resetFunc());
		}
		IsEnabled = base.Count > 0;
		Sort<object>(AggregateIniValue.SortKeySelector);
	}

	public virtual void FromIniValues(IEnumerable<string> iniValues)
	{
		IEnumerable<T> values = iniValues?.Select(AggregateIniValue.FromINIValue<T>);
		Clear();
		AddRange(values);
		IsEnabled = base.Count > 0;
		if (_resetFunc != null)
		{
			AddRange(from r in _resetFunc()
				where !this.Any((T v) => v.IsEquivalent(r))
				select r);
		}
		Sort<object>(AggregateIniValue.SortKeySelector);
	}

	public virtual IEnumerable<string> ToIniValues()
	{
		if (string.IsNullOrWhiteSpace(IniCollectionKey))
		{
			return from d in this
				where d.ShouldSave()
				select d.ToINIValue();
		}
		return from d in this
			where d.ShouldSave()
			select IniCollectionKey + "=" + d.ToINIValue();
	}
}
