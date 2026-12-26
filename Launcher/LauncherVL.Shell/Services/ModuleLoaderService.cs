using System;
using System.IO;
using System.Linq;
using System.Reflection;
using LauncherVL.Contracts;

namespace LauncherVL.Shell.Services
{
    public class ModuleLoaderService
    {
        public string CacheRoot { get; }

        public ModuleLoaderService()
        {
            CacheRoot = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "LauncherVL",
                "Modules");
        }

        public string GetCachedDllPath(string dllName) => Path.Combine(CacheRoot, dllName);

        public ILauncherModule LoadModule(string dllPath)
        {
            if (!File.Exists(dllPath))
                throw new FileNotFoundException("Modulo UI non trovato in cache.", dllPath);

            string sessionDir = Path.Combine(CacheRoot, "sessions", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(sessionDir);
            string sessionDll = Path.Combine(sessionDir, Path.GetFileName(dllPath));
            File.Copy(dllPath, sessionDll, overwrite: true);

            Assembly asm = Assembly.LoadFrom(sessionDll);
            Type moduleType = asm.GetTypes()
                .FirstOrDefault(t => typeof(ILauncherModule).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract);

            if (moduleType == null)
                throw new InvalidOperationException("Nessuna classe ILauncherModule trovata nella DLL.");

            return (ILauncherModule)Activator.CreateInstance(moduleType);
        }
    }
}
