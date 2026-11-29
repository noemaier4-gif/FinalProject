using ViewModels;

namespace Views
{
    public partial class ClassifyPage : ContentPage
    {
        public ClassifyPage() : this(new ClassifyViewModel())
        {
        }

        public ClassifyPage(ClassifyViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
