using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using LauncherVL.Contracts;
using LauncherVL.Shell.Services;

namespace LauncherVL.Shell
{
    public partial class MainWindow : Window
    {
        private const string DllName = "LauncherVL.UI.Module.dll";
        private readonly GitHubReleaseService _releaseService =
            new GitHubReleaseService("TUO_USER_OR_ORG", "TUO_REPO", DllName);
        private readonly ModuleLoaderService _loaderService = new ModuleLoaderService();

        public MainWindow()
        {
            InitializeComponent();
            Loaded += async (_, __) => await InitializeAsync(downloadUpdate: true);
        }

        private async void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            await InitializeAsync(downloadUpdate: true);
        }

        private async Task InitializeAsync(bool downloadUpdate)
        {
            RefreshButton.IsEnabled = false;
            string cachedDll = _loaderService.GetCachedDllPath(DllName);

            try
            {
                if (downloadUpdate)
                {
                    StatusText.Text = "Controllo nuova versione su GitHub...";
                    bool updated = await _releaseService.DownloadLatestAssetAsync(cachedDll);
                    StatusText.Text = updated ? "Modulo aggiornato da GitHub." : "Nessun aggiornamento disponibile.";
                }

                ILauncherModule module = _loaderService.LoadModule(cachedDll);
                ModuleHost.Content = module.CreateView();
                StatusText.Text = $"Caricato modulo v{module.Version}";
            }
            catch (Exception ex)
            {
                if (downloadUpdate && File.Exists(cachedDll))
                {
                    try
                    {
                        ILauncherModule fallback = _loaderService.LoadModule(cachedDll);
                        ModuleHost.Content = fallback.CreateView();
                        StatusText.Text = $"Offline: caricata cache v{fallback.Version}";
                        return;
                    }
                    catch { }
                }

                StatusText.Text = "Errore caricamento modulo";
                MessageBox.Show(ex.Message, "LauncherVL", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            finally
            {
                RefreshButton.IsEnabled = true;
            }
        }
    }
}
