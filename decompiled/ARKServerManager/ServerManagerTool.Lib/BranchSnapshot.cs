namespace ServerManagerTool.Lib;

public class BranchSnapshot
{
	public string AppIdServer = string.Empty;

	public string BranchName = string.Empty;

	public string BranchPassword = string.Empty;

	private BranchSnapshot()
	{
	}

	public static BranchSnapshot Create(ServerProfile profile)
	{
		return new BranchSnapshot
		{
			AppIdServer = (profile.SOTF_Enabled ? Config.Default.AppIdServer_SotF : string.Empty),
			BranchName = profile.BranchName,
			BranchPassword = profile.BranchPassword
		};
	}

	public static BranchSnapshot Create(ServerProfileSnapshot profile)
	{
		return new BranchSnapshot
		{
			AppIdServer = profile.AppIdServer,
			BranchName = profile.BranchName,
			BranchPassword = profile.BranchPassword
		};
	}
}
