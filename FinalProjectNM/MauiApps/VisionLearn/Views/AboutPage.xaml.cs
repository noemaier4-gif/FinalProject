using ViewModels;

namespace Views
{
    public partial class AboutPage : ContentPage
    {
        public AboutPage() : this(new AboutViewModel())
        {
        }

        public AboutPage(AboutViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
