using ViewModels;

namespace Views
{
    public partial class LogoutPage : ContentPage
    {
        public LogoutPage() : this(new LogoutViewModel())
        {
        }

        public LogoutPage(LogoutViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
