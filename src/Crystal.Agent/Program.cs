using System.Runtime.InteropServices;

if (!OperatingSystem.IsWindows())
{
    Console.Error.WriteLine("Crystal Agent 0.1 currently supports Windows only.");
    return 2;
}

if (args.Contains("--version", StringComparer.OrdinalIgnoreCase))
{
    Console.WriteLine("Crystal Agent 0.1.0");
    return 0;
}

Console.WriteLine("Crystal Agent 0.1.0");
Console.WriteLine($"Platform: {RuntimeInformation.OSDescription}");
Console.WriteLine("Status: local bootstrap only; no remote-control listener is enabled.");
Console.WriteLine("This build is a foundation for the authenticated pairing and transport implementation.");
return 0;