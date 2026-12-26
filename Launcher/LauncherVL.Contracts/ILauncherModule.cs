using System.Windows.Controls;

namespace LauncherVL.Contracts
{
    public interface ILauncherModule
    {
        string Version { get; }
        UserControl CreateView();
    }
}
