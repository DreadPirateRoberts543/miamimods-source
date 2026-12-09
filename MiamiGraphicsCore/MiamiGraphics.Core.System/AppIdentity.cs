using System;
using System.IO;

namespace MiamiGraphics.Core.System;

public static class AppIdentity
{
	public const bool IsTester = false;

	public const string Branch = "public";

	public const string DataFolderName = "MiamiGraphics";

	public const string InstallDirName = "Skype Graphics";

	public const string ExeName = "Skype Graphics";

	public const string DisplayName = "Skype Graphics";

	public const string UninstallKeyName = "MiamiGraphics";

	public const string AgentTaskName = "MiamiGraphicsAgent";

	public const string MutexPrefix = "MiamiGraphics";

	public const string OtherBranch = "testers";

	public const string ExeFileName = "Skype Graphics.exe";

	public const string RegistryKeyPath = "Software\\MiamiGraphics";

	public const string SharedFolderName = "MiamiGraphics_Shared";

	public static readonly string TesterExeName = "Skype Graphics TESTER";

	public const string OtherUninstallKeyName = "MiamiGraphics_Tester";

	public static string DataRoot => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MiamiGraphics");

	public static string SharedRoot => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MiamiGraphics_Shared");

	public static string OtherDataRoot => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MiamiGraphics_Tester");

	public static string OtherExeName => TesterExeName;

	public static string OtherInstallDirName => TesterExeName;
}
