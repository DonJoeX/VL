using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Win32;

namespace LauncherVL.UI.Module.Services
{
    public class ToolResolveResult
    {
        public int Year { get; set; }
        public string RegistryPath { get; set; }
        public string FolderPath { get; set; }
        public string ExecutablePath { get; set; }
    }

    public partial class RegistryToolService
    {
        public ToolResolveResult FindBilancioEuropeo(
            int year,
            string exePrefix = "VLBIL",
            bool fallbackToPreviousYears = true,
            int minYear = 2016)
        {
            if (year < minYear)
                return null;

            var candidateYears = new List<int> { year };
            if (fallbackToPreviousYears)
            {
                for (int y = year - 1; y >= minYear; y--)
                    candidateYears.Add(y);
            }

            foreach (int targetYear in candidateYears)
            {
                string twoDigit = (targetYear % 100).ToString("D2");
                string subKey = $@"Il Sole 24 Ore\Bilancio Europeo {targetYear}\Setup";

                foreach (var view in new[] { RegistryView.Registry32, RegistryView.Registry64 })
                {
                    string fullRegPath = view == RegistryView.Registry32
                        ? $@"HKEY_LOCAL_MACHINE\SOFTWARE\WOW6432Node\{subKey}"
                        : $@"HKEY_LOCAL_MACHINE\SOFTWARE\{subKey}";

                    using (var baseKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, view))
                    using (var key = baseKey.OpenSubKey($@"SOFTWARE\{subKey}"))
                    {
                        string folder = key?.GetValue("PathProgrammaPD")?.ToString()?.Trim().Trim('"');
                        if (string.IsNullOrWhiteSpace(folder))
                            continue;

                        // Prova prima <PREFIX><YY>.exe (es. VLBIL26.exe), poi eventuali varianti
                        string expectedExe = Path.Combine(folder, $"{exePrefix}{twoDigit}.exe");
                        string resolvedExe = File.Exists(expectedExe)
                            ? expectedExe
                            : FindExecutableInFolder(folder, exePrefix, twoDigit);

                        if (!string.IsNullOrWhiteSpace(resolvedExe))
                        {
                            return new ToolResolveResult
                            {
                                Year = targetYear,
                                RegistryPath = fullRegPath,
                                FolderPath = folder,
                                ExecutablePath = resolvedExe
                            };
                        }
                    }
                }
            }

            return null;
        }

        private static string FindExecutableInFolder(string folder, string prefix, string twoDigit)
        {
            if (!Directory.Exists(folder))
                return null;

            // 1. Corrispondenza esatta con anno a 2 cifre
            string exact = Path.Combine(folder, $"{prefix}{twoDigit}.exe");
            if (File.Exists(exact))
                return exact;

            // 2. Fallback: primo .exe che inizia con il prefisso
            string[] matches = Directory.GetFiles(folder, $"{prefix}*.exe", SearchOption.TopDirectoryOnly);
            return matches.Length > 0 ? matches[0] : null;
        }
    }
}
