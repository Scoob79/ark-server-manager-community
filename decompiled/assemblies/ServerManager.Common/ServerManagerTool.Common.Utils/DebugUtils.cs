using System.Threading.Tasks;

namespace ServerManagerTool.Common.Utils;

public static class DebugUtils
{
	public static async Task WriteFormatThreadSafeAsync(string format, params object[] args)
	{
		await TaskUtils.RunOnUIThreadAsync(delegate
		{
		});
	}
}
