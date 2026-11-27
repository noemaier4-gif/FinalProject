using System.Windows.Input;
using Models;
using Services;

namespace ViewModels
{
    public class ScanDetailsViewModel : BaseViewModel, IQueryAttributable
    {
        private readonly ScanService _scans;
        private ScanDetails? _scan;
        private string? _imagePath;

        public ScanDetails? Scan
        {
            get => _scan;
            set => SetProperty(ref _scan, value);
        }

        public string? ImagePath
        {
            get => _imagePath;
            set => SetProperty(ref _imagePath, value);
        }

        public ICommand DeleteCommand { get; }
        public ICommand MarkCorrectCommand { get; }
        public ICommand MarkWrongCommand { get; }

        public ScanDetailsViewModel(ScanService scans)
        {
            _scans = scans;
            Title = "פרטי זיהוי";
            DeleteCommand = new Command(async () => await DeleteAsync());
            MarkCorrectCommand = new Command(async () => await RunBusyAsync(() => SendFeedbackAsync(true)));
            MarkWrongCommand = new Command(async () => await RunBusyAsync(() => SendFeedbackAsync(false)));
        }

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("id", out var value) && int.TryParse(value?.ToString(), out int id))
            {
                _ = LoadAsync(id);
            }
        }

        private async Task LoadAsync(int id)
        {
            await RunBusyAsync(async () =>
            {
                Scan = await _scans.GetScanAsync(id);
                ImagePath = await _scans.GetImagePathAsync(id);
            });
        }

        private async Task SendFeedbackAsync(bool isCorrect)
        {
            if (Scan is null)
            {
                return;
            }

            string? correctedLabel = null;
            if (!isCorrect)
            {
                correctedLabel = await Shell.Current.DisplayPromptAsync(
                    "מה באמת יש בתמונה?", "כתבו בקצרה", "שמור", "ביטול",
                    initialValue: Scan.CorrectedLabel ?? string.Empty, maxLength: 100);

                if (string.IsNullOrWhiteSpace(correctedLabel))
                {
                    return;
                }
            }

            Scan = await _scans.SendFeedbackAsync(Scan.Id, isCorrect, correctedLabel);
        }

        private async Task DeleteAsync()
        {
            if (Scan is null)
            {
                return;
            }

            bool confirm = await ShowConfirmAsync("מחיקה", "למחוק את הזיהוי מההיסטוריה?", "מחק", "ביטול");
            if (!confirm)
            {
                return;
            }

            await RunBusyAsync(async () =>
            {
                await _scans.DeleteAsync(Scan.Id);
                await Shell.Current.GoToAsync("..");
            });
        }
    }
}
