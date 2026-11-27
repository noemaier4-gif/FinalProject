using Views;

namespace VisionLearn
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(RegisterPage), typeof(RegisterPage));
            Routing.RegisterRoute(nameof(ScanDetailsPage), typeof(ScanDetailsPage));
        }
    }
}
