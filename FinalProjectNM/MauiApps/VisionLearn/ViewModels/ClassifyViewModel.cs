using System.Collections.ObjectModel;
using System.Windows.Input;
using Models;
using Services;
using VisionLearn;

namespace ViewModels
{
    public class ClassifyViewModel : BaseViewModel
    {
        private readonly PhotoService _photos;
        private readonly ScanService _scans;

        private string? _imagePath;
        private ScanDetails? _result;
        private string _statusMessage = "צלמו או בחרו תמונה כדי להתחיל";

        public string? ImagePath
        {
            get => _imagePath;
            set
            {
                if (SetProperty(ref _imagePath, value))
                {
                    OnPropertyChanged(nameof(HasImage));
                    OnPropertyChanged(nameof(HasNoImage));
                }
            }
        }

        public bool HasImage => !string.IsNullOrEmpty(ImagePath);
        public bool HasNoImage => !HasImage;

        public ScanDetails? Result
        {
            get => _result;
            set
            {
                if (SetProperty(ref _result, value))
                {
                    OnPropertyChanged(nameof(HasResult));
                }
            }
        }

        public bool HasResult => Result is not null;

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public ObservableCollection<Prediction> Predictions { get; } = new();

        public bool CanTakePhoto => _photos.CanTakePhoto;

        public ICommand TakePhotoCommand { get; }
        public ICommand PickPhotoCommand { get; }
        public ICommand MarkCorrectCommand { get; }
        public ICommand MarkWrongCommand { get; }

        public ClassifyViewModel(PhotoService photos, ScanService scans)
        {
            _photos = photos;
            _scans = scans;
            Title = "זיהוי תמונה";

            TakePhotoCommand = new Command(async () => await RunBusyAsync(() => ClassifyFromAsync(_photos.TakePhotoAsync)));
            PickPhotoCommand = new Command(async () => await RunBusyAsync(() => ClassifyFromAsync(_photos.PickPhotoAsync)));
            MarkCorrectCommand = new Command(async () => await RunBusyAsync(() => SendFeedbackAsync(true)));
            MarkWrongCommand = new Command(async () => await RunBusyAsync(() => SendFeedbackAsync(false)));
        }

        private async Task ClassifyFromAsync(Func<Task<string?>> getPhoto)
        {
            string? path = await getPhoto();
            if (path is null)
            {
                return;
            }

            ImagePath = path;
            Result = null;
            Predictions.Clear();
            StatusMessage = "שולח לשרת ומזהה...";

            try
            {
                var scan = await _scans.ClassifyAsync(path);
                ShowResult(scan);
            }
            catch (ApiException)
            {
                StatusMessage = "הזיהוי נכשל, אפשר לנסות שוב";
                throw;
            }
        }

        private void ShowResult(ScanDetails scan)
        {
            Result = scan;
            Predictions.Clear();
            foreach (var prediction in scan.Predictions)
            {
                Predictions.Add(prediction);
            }

            if (scan.TopConfidence >= AppConfig.HighConfidenceThreshold)
            {
                StatusMessage = $"זה כנראה {scan.DisplayLabel}";
            }
            else if (scan.TopConfidence >= AppConfig.LowConfidenceThreshold)
            {
                StatusMessage = $"אולי {scan.DisplayLabel}? המודל לא לגמרי בטוח";
            }
            else
            {
                StatusMessage = "המודל לא בטוח מה יש בתמונה. כדאי לנסות תמונה ברורה יותר";
            }
        }

        private async Task SendFeedbackAsync(bool isCorrect)
        {
            if (Result is null)
            {
                return;
            }

            string? correctedLabel = null;
            if (!isCorrect)
            {
                correctedLabel = await Shell.Current.DisplayPromptAsync(
                    "מה באמת יש בתמונה?", "כתבו בקצרה (באנגלית או בעברית)", "שמור", "ביטול", maxLength: 100);

                if (string.IsNullOrWhiteSpace(correctedLabel))
                {
                    return;
                }
            }

            Result = await _scans.SendFeedbackAsync(Result.Id, isCorrect, correctedLabel);
            StatusMessage = isCorrect ? "תודה! המשוב נשמר" : "תודה! התיקון נשמר בהיסטוריה";
        }
    }
}
