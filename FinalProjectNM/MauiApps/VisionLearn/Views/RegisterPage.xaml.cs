using Services;
using ViewModels;

namespace Views
{
    public partial class RegisterPage : ContentPage
    {
        public RegisterPage() : this(new RegisterViewModel(new DatabaseService()))
        {
        }

        public RegisterPage(RegisterViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
