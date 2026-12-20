using Services;
using ViewModels;

namespace Views
{
    public partial class ContactPage : ContentPage
    {
        private readonly ContactViewModel _viewModel;

        public ContactPage() : this(new ContactViewModel(new SQLiteDatabaseService()))
        {
        }

        public ContactPage(ContactViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            BindingContext = _viewModel;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            _viewModel.Load();
        }
    }
}
