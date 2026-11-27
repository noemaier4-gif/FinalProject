using ViewModels;

namespace Views
{
    public partial class ScanDetailsPage : ContentPage
    {
        public ScanDetailsPage(ScanDetailsViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
