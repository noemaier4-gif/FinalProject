using Services;
using ViewModels;

namespace Views
{
    public partial class ChangePasswordPage : ContentPage
    {
        public ChangePasswordPage() : this(new ChangePasswordViewModel(new SQLiteDatabaseService()))
        {
        }

        public ChangePasswordPage(ChangePasswordViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
