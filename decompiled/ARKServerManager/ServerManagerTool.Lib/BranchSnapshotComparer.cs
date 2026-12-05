using System;
using System.Collections.Generic;

namespace ServerManagerTool.Lib;

public class BranchSnapshotComparer : IEqualityComparer<BranchSnapshot>
{
	public bool Equals(BranchSnapshot x, BranchSnapshot y)
	{
		if (x == y)
		{
			return true;
		}
		if (x == null || y == null)
		{
			return false;
		}
		if (string.Equals(x.AppIdServer ?? string.Empty, y.AppIdServer ?? string.Empty, StringComparison.OrdinalIgnoreCase))
		{
			return string.Equals(x.BranchName ?? string.Empty, y.BranchName ?? string.Empty, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	public int GetHashCode(BranchSnapshot snapshot)
	{
		if (snapshot == null)
		{
			return 0;
		}
		return (snapshot.AppIdServer + "-" + snapshot.BranchName).GetHashCode();
	}
}
