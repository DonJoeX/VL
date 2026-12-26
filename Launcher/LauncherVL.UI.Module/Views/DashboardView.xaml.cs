using System.Windows.Controls;
using LauncherVL.Contracts;

namespace LauncherVL.UI.Module.Views
{
    public partial class DashboardView : UserControl, ILauncherModule
    {
        public string Version => "1.0.0";

        public DashboardView()
        {
            InitializeComponent();
        }

        public UserControl CreateView() => new DashboardView();
    }
}
