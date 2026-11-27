using ViewModels;

namespace Views
{
    public partial class ClassifyPage : ContentPage
    {
        public ClassifyPage(ClassifyViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
