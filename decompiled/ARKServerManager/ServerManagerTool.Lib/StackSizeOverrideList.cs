using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using ServerManagerTool.Common.Model;

namespace ServerManagerTool.Lib;

[DataContract]
public class StackSizeOverrideList : AggregateIniValueList<StackSizeOverride>
{
	public StackSizeOverrideList(string aggregateValueName)
		: base(aggregateValueName, (Func<IEnumerable<StackSizeOverride>>)null)
	{
	}

	public IEnumerable<string> RenderToView()
	{
		List<string> result = new List<string>();
		using (IEnumerator<StackSizeOverride> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				StackSizeOverride current = enumerator.Current;
				if (current.Quantity != null)
				{
					current.IgnoreMultiplier = current.Quantity.IgnoreMultiplier;
					current.MaxItemQuantity = current.Quantity.MaxItemQuantity;
				}
			}
		}
		Update();
		return result;
	}

	public void RenderToModel()
	{
		using IEnumerator<StackSizeOverride> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			StackSizeOverride current = enumerator.Current;
			if (current.Quantity != null)
			{
				current.Quantity.IgnoreMultiplier = current.IgnoreMultiplier;
				current.Quantity.MaxItemQuantity = current.MaxItemQuantity;
			}
		}
	}

	public void Update()
	{
		base.IsEnabled = base.Count > 0;
		using IEnumerator<StackSizeOverride> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			enumerator.Current.Update();
		}
	}
}
