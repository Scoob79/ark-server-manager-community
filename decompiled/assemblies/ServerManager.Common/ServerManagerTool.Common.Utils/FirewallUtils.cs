using System;
using System.Collections.Generic;
using System.Linq;
using WindowsFirewallHelper;
using WindowsFirewallHelper.FirewallRules;

namespace ServerManagerTool.Common.Utils;

public static class FirewallUtils
{
	public static bool CreateFirewallRules(string exeName, List<int> ports, string ruleName, string description = "", string group = "")
	{
		if (FirewallWAS.IsSupported(new COMTypeResolver()))
		{
			IFirewall instance = FirewallManager.Instance;
			DeleteFirewallRules(exeName);
			IFirewallRule firewallRule = instance.CreateApplicationRule(FirewallProfiles.Domain | FirewallProfiles.Private | FirewallProfiles.Public, ruleName + " TCP", FirewallAction.Allow, exeName, FirewallProtocol.TCP);
			if (firewallRule != null)
			{
				firewallRule.Direction = FirewallDirection.Inbound;
				firewallRule.IsEnable = true;
				firewallRule.LocalPorts = ports.Select((int p) => (ushort)p).ToArray();
				if (firewallRule is FirewallWASRule firewallWASRule)
				{
					firewallWASRule.Description = description;
					firewallWASRule.Grouping = group;
				}
				instance.Rules.Add(firewallRule);
			}
			firewallRule = instance.CreateApplicationRule(FirewallProfiles.Domain | FirewallProfiles.Private | FirewallProfiles.Public, ruleName + " UDP", FirewallAction.Allow, exeName, FirewallProtocol.UDP);
			if (firewallRule != null)
			{
				firewallRule.Direction = FirewallDirection.Inbound;
				firewallRule.IsEnable = true;
				firewallRule.LocalPorts = ports.Select((int p) => (ushort)p).ToArray();
				if (firewallRule is FirewallWASRule firewallWASRule2)
				{
					firewallWASRule2.Description = description;
					firewallWASRule2.Grouping = group;
				}
				instance.Rules.Add(firewallRule);
			}
			return true;
		}
		return false;
	}

	public static bool DeleteFirewallRules(string exeName)
	{
		if (FirewallWAS.IsSupported(new COMTypeResolver()))
		{
			IFirewall firewallManager = FirewallManager.Instance;
			List<IFirewallRule> list = (from IFirewallRule r in firewallManager.Rules
				where !string.IsNullOrWhiteSpace(r.ApplicationName) && r.ApplicationName.Equals(exeName, StringComparison.OrdinalIgnoreCase)
				select r).ToList();
			if (list != null && list.Count > 0)
			{
				list.ForEach(delegate(IFirewallRule r)
				{
					firewallManager.Rules.Remove(r);
				});
			}
			return true;
		}
		return false;
	}
}
