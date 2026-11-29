using ViewModels;

namespace Views
{
    public partial class HistoryPage : ContentPage
    {
        public HistoryPage() : this(new HistoryViewModel())
        {
        }

        public HistoryPage(HistoryViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
