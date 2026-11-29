using ViewModels;

namespace Views
{
    public partial class ScanDetailsPage : ContentPage
    {
        public ScanDetailsPage() : this(new ScanDetailsViewModel())
        {
        }

        public ScanDetailsPage(ScanDetailsViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
