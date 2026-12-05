using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Numerics;
using ServerManagerTool.Common.Utils;

namespace ServerManagerTool.Common.Model;

public class ProcessorAffinityList : SortableObservableCollection<ProcessorAffinityItem>
{
	private bool _allProcessors;

	public bool AllProcessors
	{
		get
		{
			return _allProcessors;
		}
		set
		{
			_allProcessors = value;
			OnPropertyChanged(new PropertyChangedEventArgs("AllProcessors"));
		}
	}

	public BigInteger AffinityValue
	{
		get
		{
			if (AllProcessors || this.Count((ProcessorAffinityItem i) => i.Selected) == base.Count)
			{
				return BigInteger.Zero;
			}
			BigInteger zero = BigInteger.Zero;
			foreach (BigInteger item in from i in this
				where i.Selected
				select i.AffinityValue)
			{
				zero += item;
			}
			return zero;
		}
	}

	public ProcessorAffinityList(BigInteger affinityValue)
	{
		AllProcessors = true;
		PopulateAffinities(affinityValue);
	}

	private void PopulateAffinities(BigInteger affinityValue)
	{
		IEnumerable<BigInteger> processorAffinityList = ProcessUtils.GetProcessorAffinityList();
		int num = 0;
		if (!ProcessUtils.IsProcessorAffinityValid(affinityValue))
		{
			affinityValue = BigInteger.Zero;
		}
		foreach (BigInteger item in processorAffinityList)
		{
			if (!(item == 0L))
			{
				Add(new ProcessorAffinityItem
				{
					Selected = (affinityValue == BigInteger.Zero || (affinityValue & item) == item),
					AffinityValue = item,
					Description = $"{num}"
				});
				num++;
			}
		}
		BigInteger zero = BigInteger.Zero;
		if (this.Count((ProcessorAffinityItem i) => i.Selected) != base.Count)
		{
			foreach (BigInteger item2 in from i in this
				where i.Selected
				select i.AffinityValue)
			{
				zero += item2;
			}
		}
		AllProcessors = zero == BigInteger.Zero;
	}
}
