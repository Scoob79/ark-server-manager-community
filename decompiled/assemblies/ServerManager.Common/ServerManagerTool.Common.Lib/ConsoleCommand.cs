using System.Collections.Generic;
using ServerManagerTool.Common.Enums;

namespace ServerManagerTool.Common.Lib;

public class ConsoleCommand
{
	public ConsoleStatus status;

	public string rawCommand;

	public string command;

	public string args;

	public bool suppressCommand;

	public bool suppressOutput;

	public IEnumerable<string> lines = new string[0];
}
