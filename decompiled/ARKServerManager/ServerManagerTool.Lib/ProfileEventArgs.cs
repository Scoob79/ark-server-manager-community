using System;

namespace ServerManagerTool.Lib;

public class ProfileEventArgs : EventArgs
{
	public ServerProfile Profile;

	public ProfileEventArgs(ServerProfile profile)
	{
		Profile = profile;
	}
}
