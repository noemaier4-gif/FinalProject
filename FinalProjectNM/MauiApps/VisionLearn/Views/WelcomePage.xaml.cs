using ViewModels;

namespace Views
{
    public partial class WelcomePage : ContentPage
    {
        private readonly WelcomeViewModel _viewModel;

        public WelcomePage() : this(new WelcomeViewModel())
        {
        }

        public WelcomePage(WelcomeViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            BindingContext = _viewModel;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            _viewModel.Refresh();
        }
    }
}
