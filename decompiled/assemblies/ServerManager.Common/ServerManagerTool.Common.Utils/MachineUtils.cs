using System;
using System.DirectoryServices.ActiveDirectory;
using System.Linq;
using System.Management;
using System.Runtime.InteropServices;
using NLog;

namespace ServerManagerTool.Common.Utils;

public static class MachineUtils
{
	private const int OS_ANYSERVER = 29;

	private static readonly Logger _logger = LogManager.GetCurrentClassLogger();

	[DllImport("shlwapi.dll", EntryPoint = "#437", SetLastError = true)]
	private static extern bool IsOS(int os);

	public static bool IsWindowsServer()
	{
		return IsOS(29);
	}

	public static bool IsThisMachineADomainController()
	{
		try
		{
			Domain currentDomain = Domain.GetCurrentDomain();
			if (currentDomain == null)
			{
				return false;
			}
			string thisMachine = $"{Environment.MachineName}.{currentDomain}".ToLower();
			return currentDomain.DomainControllers.OfType<DomainController>().Any((DomainController dc) => dc.Name.Equals(thisMachine, StringComparison.OrdinalIgnoreCase));
		}
		catch (ActiveDirectoryObjectNotFoundException ex)
		{
			_logger.Debug("IsThisMachineADomainController checked. " + ex.Message);
			return false;
		}
		catch (ActiveDirectoryOperationException ex2)
		{
			_logger.Debug("IsThisMachineADomainController checked. " + ex2.Message);
			return false;
		}
		catch (Exception ex3)
		{
			_logger.Error("IsThisMachineADomainController. " + ex3.Message + "\r\n" + ex3.StackTrace);
			return false;
		}
	}

	public static bool IsThisMachinePartOfADomain()
	{
		return (bool)new ManagementObject($"Win32_ComputerSystem.Name='{Environment.MachineName}'")["PartOfDomain"];
	}
}
