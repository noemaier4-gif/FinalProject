using Services;
using ViewModels;

namespace Views
{
    public partial class LoginPage : ContentPage
    {
        public LoginPage() : this(new LoginViewModel(new SQLiteDatabaseService()))
        {
        }

        public LoginPage(LoginViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
