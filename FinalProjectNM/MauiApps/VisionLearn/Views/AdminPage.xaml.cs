using Services;
using ViewModels;

namespace Views
{
    public partial class AdminPage : ContentPage
    {
        private readonly AdminViewModel _viewModel;

        public AdminPage() : this(new AdminViewModel(new SQLiteDatabaseService()))
        {
        }

        public AdminPage(AdminViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            BindingContext = _viewModel;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _viewModel.LoadAsync();
        }
    }
}
