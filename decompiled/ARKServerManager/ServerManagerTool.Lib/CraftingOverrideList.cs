using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using ServerManagerTool.Common.Model;

namespace ServerManagerTool.Lib;

[DataContract]
public class CraftingOverrideList : AggregateIniValueList<CraftingOverride>
{
	public CraftingOverrideList(string aggregateValueName)
		: base(aggregateValueName, (Func<IEnumerable<CraftingOverride>>)null)
	{
	}

	public IEnumerable<string> RenderToView()
	{
		Update();
		return new List<string>();
	}

	public void RenderToModel()
	{
	}

	public void Update(bool recursive = true)
	{
		base.IsEnabled = base.Count > 0;
		using IEnumerator<CraftingOverride> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			enumerator.Current.Update(recursive);
		}
	}
}
