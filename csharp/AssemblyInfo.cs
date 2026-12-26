using System.Reflection;

// Without these attributes Windows shows a fallback string (looked like random
// letters/numbers) in Task Manager, the file properties sheet and the tray.
// AssemblyTitle doubles as the FileDescription Task Manager displays.
[assembly: AssemblyTitle("Maxel")]
[assembly: AssemblyDescription("Maxel - Dynamic Island for Windows 10 and 11")]
[assembly: AssemblyProduct("Maxel")]
[assembly: AssemblyCompany("Maxel")]
[assembly: AssemblyCopyright("Copyright (c) 2026 Maxel")]
[assembly: AssemblyTrademark("Maxel")]
// The number comes from version.txt at build time (Maxel.Core.AppVersion).
[assembly: AssemblyVersion(Maxel.Core.AppVersion.Value)]
[assembly: AssemblyFileVersion(Maxel.Core.AppVersion.Value)]
[assembly: AssemblyInformationalVersion(Maxel.Core.AppVersion.Value)]
