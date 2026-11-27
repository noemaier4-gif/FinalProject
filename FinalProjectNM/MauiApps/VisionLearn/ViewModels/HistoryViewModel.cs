using System.Collections.ObjectModel;
using System.Windows.Input;
using Models;
using Services;
using Views;

namespace ViewModels
{
    public class HistoryViewModel : BaseViewModel
    {
        private readonly ScanService _scans;
        private string _searchText = string.Empty;
        private ScanSummary? _selectedScan;
        private bool _isRefreshing;
        private CancellationTokenSource? _searchDelay;

        public ObservableCollection<ScanSummary> Scans { get; } = new();

        public string SearchText
        {
            get => _searchText;
            set
            {
                if (SetProperty(ref _searchText, value))
                {
                    _ = SearchWithDelayAsync();
                }
            }
        }

        public ScanSummary? SelectedScan
        {
            get => _selectedScan;
            set
            {
                if (SetProperty(ref _selectedScan, value) && value is not null)
                {
                    _ = OpenScanAsync(value);
                }
            }
        }

        public bool IsRefreshing
        {
            get => _isRefreshing;
            set => SetProperty(ref _isRefreshing, value);
        }

        public bool IsEmpty => Scans.Count == 0 && !IsLoading;

        public ICommand RefreshCommand { get; }

        public HistoryViewModel(ScanService scans)
        {
            _scans = scans;
            Title = "היסטוריית זיהויים";
            RefreshCommand = new Command(async () => await LoadAsync());
        }

        public async Task LoadAsync()
        {
            await RunBusyAsync(async () =>
            {
                var items = await _scans.GetScansAsync(SearchText);

                Scans.Clear();
                foreach (var item in items)
                {
                    Scans.Add(item);
                }
            });

            IsRefreshing = false;
            OnPropertyChanged(nameof(IsEmpty));

            await LoadThumbnailsAsync();
        }

        private async Task LoadThumbnailsAsync()
        {
            foreach (var scan in Scans.ToList())
            {
                if (scan.LocalImagePath is null)
                {
                    scan.LocalImagePath = await _scans.GetImagePathAsync(scan.Id);
                }
            }
        }

        private async Task SearchWithDelayAsync()
        {
            _searchDelay?.Cancel();
            _searchDelay = new CancellationTokenSource();
            var token = _searchDelay.Token;

            try
            {
                await Task.Delay(400, token);
                await LoadAsync();
            }
            catch (TaskCanceledException)
            {
            }
        }

        private async Task OpenScanAsync(ScanSummary scan)
        {
            SelectedScan = null;
            await Shell.Current.GoToAsync($"{nameof(ScanDetailsPage)}?id={scan.Id}");
        }
    }
}
