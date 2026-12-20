using Services;
using ViewModels;

namespace Views
{
    public partial class RegisterPage : ContentPage
    {
        public RegisterPage() : this(new RegisterViewModel(new SQLiteDatabaseService()))
        {
        }

        public RegisterPage(RegisterViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
