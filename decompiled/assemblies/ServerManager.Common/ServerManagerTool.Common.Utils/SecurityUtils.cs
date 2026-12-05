using System;
using System.DirectoryServices.AccountManagement;
using System.IO;
using System.Net;
using System.Security;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text;
using NLog;

namespace ServerManagerTool.Common.Utils;

public static class SecurityUtils
{
	private const string PasswordChars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

	private const string GROUP_USERSBUILTIN = "BUILTIN\\Users";

	private static readonly Logger _logger = LogManager.GetCurrentClassLogger();

	private static int callCount = 0;

	public static string GeneratePassword(int count)
	{
		StringBuilder stringBuilder = new StringBuilder(count);
		Random random = new Random((int)DateTime.Now.Ticks + callCount);
		callCount++;
		for (int i = 0; i < count; i++)
		{
			stringBuilder.Append("abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789"[random.Next("abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789".Length)]);
		}
		return stringBuilder.ToString();
	}

	public static bool IsAdministrator()
	{
		return new WindowsPrincipal(WindowsIdentity.GetCurrent()).IsInRole(WindowsBuiltInRole.Administrator);
	}

	public static bool SetDirectoryOwnershipForAllUsers(string directory)
	{
		if (string.IsNullOrWhiteSpace(directory) || !Directory.Exists(directory))
		{
			return true;
		}
		try
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(directory);
			DirectorySecurity accessControl = directoryInfo.GetAccessControl(AccessControlSections.Access);
			InheritanceFlags inheritanceFlags = InheritanceFlags.None;
			FileSystemAccessRule rule = new FileSystemAccessRule("BUILTIN\\Users", FileSystemRights.FullControl, inheritanceFlags, PropagationFlags.NoPropagateInherit, AccessControlType.Allow);
			accessControl.ModifyAccessRule(AccessControlModification.Set, rule, out var modified);
			if (!modified)
			{
				return false;
			}
			inheritanceFlags = InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit;
			rule = new FileSystemAccessRule("BUILTIN\\Users", FileSystemRights.FullControl, inheritanceFlags, PropagationFlags.InheritOnly, AccessControlType.Allow);
			accessControl.ModifyAccessRule(AccessControlModification.Add, rule, out modified);
			if (!modified)
			{
				return false;
			}
			directoryInfo.SetAccessControl(accessControl);
			return true;
		}
		catch (Exception ex)
		{
			_logger.Error("SetDirectoryOwnershipForAllUsers. " + ex.Message + "\r\n" + ex.StackTrace);
			return false;
		}
	}

	public static bool SetFileOwnershipForAllUsers(string file)
	{
		if (string.IsNullOrWhiteSpace(file) || !File.Exists(file))
		{
			return true;
		}
		try
		{
			FileInfo fileInfo = new FileInfo(file);
			FileSecurity accessControl = fileInfo.GetAccessControl(AccessControlSections.Access);
			InheritanceFlags inheritanceFlags = InheritanceFlags.None;
			FileSystemAccessRule rule = new FileSystemAccessRule("BUILTIN\\Users", FileSystemRights.FullControl, inheritanceFlags, PropagationFlags.NoPropagateInherit, AccessControlType.Allow);
			accessControl.ModifyAccessRule(AccessControlModification.Set, rule, out var modified);
			if (!modified)
			{
				return false;
			}
			fileInfo.SetAccessControl(accessControl);
			return true;
		}
		catch (Exception ex)
		{
			_logger.Error("SetFileOwnershipForAllUsers. " + ex.Message + "\r\n" + ex.StackTrace);
			return false;
		}
	}

	public static bool DoesLocalWindowsAccountExist(string username)
	{
		try
		{
			if (MachineUtils.IsThisMachineADomainController())
			{
				throw new Exception("This computer reports to be a domain controller.");
			}
			PrincipalContext principalContext = new PrincipalContext(ContextType.Machine, Environment.MachineName);
			if (principalContext == null)
			{
				principalContext = new PrincipalContext(ContextType.Machine);
			}
			if (principalContext == null)
			{
				throw new Exception("Could not create instance of the PrincipalContext (" + Environment.MachineName + ").");
			}
			UserPrincipal userPrincipal = UserPrincipal.FindByIdentity(principalContext, IdentityType.Name, username);
			if (userPrincipal == null || !userPrincipal.Enabled.HasValue || !userPrincipal.Enabled.Value || userPrincipal.IsAccountLockedOut())
			{
				return false;
			}
			SecurityIdentifier securityIdentifier = new SecurityIdentifier(WellKnownSidType.BuiltinUsersSid, null);
			GroupPrincipal groupPrincipal = GroupPrincipal.FindByIdentity(principalContext, IdentityType.Sid, securityIdentifier.Value);
			if (groupPrincipal == null || !groupPrincipal.Members.Contains(userPrincipal))
			{
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			_logger.Error("DoesLocalWindowsAccountExist. " + ex.Message + "\r\n" + ex.StackTrace);
			return false;
		}
	}

	public static bool CreateLocalWindowsAccount(string username, string password, string displayName, string description, bool userCannotChangePassword, bool passwordNeverExpires)
	{
		try
		{
			if (MachineUtils.IsThisMachineADomainController())
			{
				throw new Exception("This computer reports to be a domain controller. User cannot be created.");
			}
			PrincipalContext principalContext = new PrincipalContext(ContextType.Machine, Environment.MachineName);
			if (principalContext == null)
			{
				principalContext = new PrincipalContext(ContextType.Machine);
			}
			if (principalContext == null)
			{
				throw new Exception("Could not create instance of the PrincipalContext (" + Environment.MachineName + ").");
			}
			UserPrincipal userPrincipal = UserPrincipal.FindByIdentity(principalContext, IdentityType.Name, username);
			if (userPrincipal == null)
			{
				userPrincipal = new UserPrincipal(principalContext)
				{
					Name = username,
					DisplayName = displayName,
					Description = description
				};
				if (userPrincipal == null)
				{
					throw new Exception("Could not create new instance of the UserPrincipal (" + username + ").");
				}
			}
			userPrincipal.Enabled = true;
			userPrincipal.PasswordNeverExpires = passwordNeverExpires;
			userPrincipal.UserCannotChangePassword = userCannotChangePassword;
			userPrincipal.SetPassword(password);
			if (userPrincipal.IsAccountLockedOut())
			{
				userPrincipal.UnlockAccount();
			}
			userPrincipal.Save();
			SecurityIdentifier securityIdentifier = new SecurityIdentifier(WellKnownSidType.BuiltinUsersSid, null);
			if (securityIdentifier == null)
			{
				throw new Exception("Could not find instance of the SecurityIdentifier (WellKnownSidType.BuiltinUsersSid).");
			}
			GroupPrincipal groupPrincipal = GroupPrincipal.FindByIdentity(principalContext, IdentityType.Sid, securityIdentifier.Value);
			if (groupPrincipal == null)
			{
				throw new Exception("Could not find instance of the GroupPrincipal (USERS).");
			}
			if (!groupPrincipal.Members.Contains(userPrincipal))
			{
				groupPrincipal.Members.Add(userPrincipal);
				groupPrincipal.Save();
			}
			return true;
		}
		catch (Exception ex)
		{
			_logger.Error("CreateLocalWindowsAccount. " + ex.Message + "\r\n" + ex.StackTrace);
			return false;
		}
	}

	public static bool ChangeWindowsAccountPassword(string username, string password)
	{
		try
		{
			if (MachineUtils.IsThisMachineADomainController())
			{
				throw new Exception("This computer reports to be a domain controller. User password cannot be changed.");
			}
			PrincipalContext principalContext = new PrincipalContext(ContextType.Machine, Environment.MachineName);
			if (principalContext == null)
			{
				principalContext = new PrincipalContext(ContextType.Machine);
			}
			if (principalContext == null)
			{
				throw new Exception("Could not create instance of the PrincipalContext (" + Environment.MachineName + ").");
			}
			UserPrincipal obj = UserPrincipal.FindByIdentity(principalContext, IdentityType.Name, username) ?? throw new Exception("Could not find instance of the UserPrincipal (" + username + ").");
			obj.SetPassword(password);
			obj.Save();
			return true;
		}
		catch (Exception ex)
		{
			_logger.Error("ChangeWindowsAccountPassword. " + ex.Message + "\r\n" + ex.StackTrace);
			return false;
		}
	}

	public static bool DeleteLocalWindowsAccount(string username)
	{
		try
		{
			if (MachineUtils.IsThisMachineADomainController())
			{
				throw new Exception("This computer reports to be a domain controller. User cannot be deleted.");
			}
			PrincipalContext principalContext = new PrincipalContext(ContextType.Machine, Environment.MachineName);
			if (principalContext == null)
			{
				principalContext = new PrincipalContext(ContextType.Machine);
			}
			if (principalContext == null)
			{
				throw new Exception("Could not create instance of the PrincipalContext (" + Environment.MachineName + ").");
			}
			UserPrincipal userPrincipal = UserPrincipal.FindByIdentity(principalContext, IdentityType.Name, username);
			if (userPrincipal == null)
			{
				throw new Exception("Could not find instance of the UserPrincipal (" + username + ").");
			}
			SecurityIdentifier securityIdentifier = new SecurityIdentifier(WellKnownSidType.BuiltinUsersSid, null);
			if (securityIdentifier != null)
			{
				GroupPrincipal groupPrincipal = GroupPrincipal.FindByIdentity(principalContext, IdentityType.Sid, securityIdentifier.Value);
				if (groupPrincipal != null && groupPrincipal.Members.Contains(userPrincipal))
				{
					groupPrincipal.Members.Remove(userPrincipal);
				}
			}
			userPrincipal.Delete();
			return true;
		}
		catch (Exception ex)
		{
			_logger.Error("DeleteLocalWindowsAccount. " + ex.Message + "\r\n" + ex.StackTrace);
			return false;
		}
	}

	public static SecureString GetSecureString(string sourceString)
	{
		SecureString secureString = new SecureString();
		foreach (char c in sourceString)
		{
			secureString.AppendChar(c);
		}
		return secureString;
	}

	public static SecurityProtocolType GetSecurityProtocol(int securityProtocolValue)
	{
		if (Enum.TryParse<SecurityProtocolType>(securityProtocolValue.ToString(), out var result))
		{
			return result;
		}
		return SecurityProtocolType.Tls12;
	}
}
