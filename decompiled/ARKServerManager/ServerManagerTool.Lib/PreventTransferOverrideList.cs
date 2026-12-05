using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using ServerManagerTool.Common.Model;

namespace ServerManagerTool.Lib;

[DataContract]
public class PreventTransferOverrideList : AggregateIniValueList<PreventTransferOverride>
{
	public PreventTransferOverrideList(string aggregateValueName)
		: base(aggregateValueName, (Func<IEnumerable<PreventTransferOverride>>)null)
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

	public void Update()
	{
		base.IsEnabled = base.Count > 0;
		using IEnumerator<PreventTransferOverride> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			enumerator.Current.Update();
		}
	}
}
