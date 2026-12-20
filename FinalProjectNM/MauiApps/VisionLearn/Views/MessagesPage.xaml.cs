using Services;
using ViewModels;

namespace Views
{
    public partial class MessagesPage : ContentPage
    {
        private readonly MessagesViewModel _viewModel;

        public MessagesPage() : this(new MessagesViewModel(new SQLiteDatabaseService()))
        {
        }

        public MessagesPage(MessagesViewModel viewModel)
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
