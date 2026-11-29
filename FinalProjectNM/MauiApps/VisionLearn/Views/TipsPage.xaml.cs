using ViewModels;

namespace Views
{
    public partial class TipsPage : ContentPage
    {
        public TipsPage() : this(new TipsViewModel())
        {
        }

        public TipsPage(TipsViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
