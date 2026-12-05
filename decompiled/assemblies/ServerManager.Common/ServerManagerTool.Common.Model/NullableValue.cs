using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using ServerManagerTool.Common.Interfaces;

namespace ServerManagerTool.Common.Model;

public class NullableValue<T> : INotifyPropertyChanged, INullableValue
{
	private Dictionary<string, object> _properties = new Dictionary<string, object>();

	public bool HasValue
	{
		get
		{
			return Get<bool>("HasValue");
		}
		set
		{
			Set(value, "HasValue");
		}
	}

	public T DefaultValue
	{
		get
		{
			return Get<T>("DefaultValue");
		}
		set
		{
			Set(value, "DefaultValue");
		}
	}

	public T Value
	{
		get
		{
			return Get<T>("Value");
		}
		set
		{
			Set(value, "Value");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public NullableValue()
	{
		HasValue = false;
		Value = default(T);
		DefaultValue = default(T);
	}

	public NullableValue(T value)
	{
		HasValue = value != null;
		Value = value;
		DefaultValue = value;
	}

	public NullableValue(bool hasValue, T value)
	{
		HasValue = hasValue;
		Value = value;
		DefaultValue = value;
	}

	public NullableValue(T value, T defaultValue)
		: this(value)
	{
		DefaultValue = defaultValue;
	}

	public NullableValue(bool hasValue, T value, T defaultValue)
		: this(hasValue, value)
	{
		DefaultValue = defaultValue;
	}

	public INullableValue Clone()
	{
		return new NullableValue<T>(HasValue, Value, DefaultValue);
	}

	public bool Equals(T value)
	{
		if (HasValue)
		{
			return object.Equals(value, Value);
		}
		return false;
	}

	public NullableValue<T> SetValue(T value)
	{
		HasValue = true;
		Value = value;
		return this;
	}

	public NullableValue<T> SetValue(bool hasValue, T value)
	{
		HasValue = hasValue;
		Value = value;
		return this;
	}

	public void SetValue(object value)
	{
		if (value != null && value is NullableValue<T>)
		{
			HasValue = ((NullableValue<T>)value).HasValue;
			Value = ((NullableValue<T>)value).Value;
			DefaultValue = ((NullableValue<T>)value).DefaultValue;
		}
	}

	public override string ToString()
	{
		if (!HasValue)
		{
			return string.Empty;
		}
		return Value.ToString();
	}

	protected T2 Get<T2>([CallerMemberName] string name = null)
	{
		object value = null;
		Dictionary<string, object> properties = _properties;
		if (properties != null && properties.TryGetValue(name, out value))
		{
			if (value != null)
			{
				return (T2)value;
			}
			return default(T2);
		}
		return default(T2);
	}

	protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	protected void Set<T2>(T2 value, [CallerMemberName] string name = null)
	{
		if (!object.Equals(value, Get<T2>(name)))
		{
			if (_properties == null)
			{
				_properties = new Dictionary<string, object>();
			}
			_properties[name] = value;
			OnPropertyChanged(name);
		}
	}
}
