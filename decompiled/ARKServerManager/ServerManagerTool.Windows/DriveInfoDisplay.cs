using System.IO;
using WPFSharp.Globalizer;

namespace ServerManagerTool.Windows;

public class DriveInfoDisplay
{
	private const decimal DIVISOR = 1024m;

	private static readonly string[] suffixes = new string[6] { "Bytes", "KB", "MB", "GB", "TB", "PB" };

	private readonly GlobalizedApplication _globalizer = GlobalizedApplication.Instance;

	public DriveInfo DriveInfo { get; set; }

	public string Line1
	{
		get
		{
			if (DriveInfo == null)
			{
				return string.Empty;
			}
			return (string.IsNullOrWhiteSpace(DriveInfo.VolumeLabel) ? _globalizer.GetResourceString("DataDirectory_LocalDiskLabel") : DriveInfo.VolumeLabel) + " (" + DriveInfo.Name.Replace("\\", string.Empty) + ")";
		}
	}

	public string Line2
	{
		get
		{
			if (DriveInfo == null)
			{
				return string.Empty;
			}
			return string.Format(_globalizer.GetResourceString("DataDirectory_DriveLine2Label"), FormatSize(DriveInfo.TotalFreeSpace), FormatSize(DriveInfo.TotalSize));
		}
	}

	public DriveInfoDisplay(DriveInfo driveInfo)
	{
		DriveInfo = driveInfo;
	}

	public static string FormatSize(long bytes)
	{
		int num = 0;
		decimal num2 = bytes;
		while (num2 / 1024m >= 1m)
		{
			num2 /= 1024m;
			num++;
		}
		return $"{num2:n2} {suffixes[num]}";
	}
}
