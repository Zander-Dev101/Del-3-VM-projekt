using System;
using System.Runtime.InteropServices;

string os;

if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
{
    os = "Windows";
}
else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
{
    os = "Linux";
}
else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
{
    os = "MacOS";
}
else
{
    os = "Ukendt";
}

string homeDirectory = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

Console.WriteLine($"Din OS: {os}");
Console.WriteLine($"Din home directory er: {homeDirectory}");