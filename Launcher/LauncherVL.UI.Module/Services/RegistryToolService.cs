using System;
using System.IO;
using Microsoft.Win32;

namespace LauncherVL.UI.Module.Services
{
    public class RegistryToolService
    {
        public string FindExecutablePath(string subKeyPath, string valueName)
        {
            foreach (var view in new[] { RegistryView.Registry64, RegistryView.Registry32 })
            {
                using (var baseKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, view))
                using (var key = baseKey.OpenSubKey(subKeyPath))
                {
                    var path = key?.GetValue(valueName)?.ToString();
                    if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
                        return path;
                }
            }
            return null;
        }
    }
}
