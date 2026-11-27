using System.Collections.ObjectModel;
using System.Windows.Input;
using Models;
using Services;

namespace ViewModels
{
    public class ProfileViewModel : BaseViewModel
    {
        private readonly AuthService _auth;
        private readonly SessionService _session;
        private readonly ScanService _scans;
        private UserStats? _stats;

        public string Username => _session.Current?.Username ?? string.Empty;

        public UserStats? Stats
        {
            get => _stats;
            set => SetProperty(ref _stats, value);
        }

        public ObservableCollection<LabelCount> TopLabels { get; } = new();

        public ICommand LogoutCommand { get; }
        public ICommand RefreshCommand { get; }

        public ProfileViewModel(AuthService auth, SessionService session, ScanService scans)
        {
            _auth = auth;
            _session = session;
            _scans = scans;
            Title = "הפרופיל שלי";
            LogoutCommand = new Command(async () => await LogoutAsync());
            RefreshCommand = new Command(async () => await LoadAsync());
        }

        public async Task LoadAsync()
        {
            OnPropertyChanged(nameof(Username));

            await RunBusyAsync(async () =>
            {
                Stats = await _scans.GetStatsAsync();
                TopLabels.Clear();
                foreach (var label in Stats.TopLabels)
                {
                    TopLabels.Add(label);
                }
            });
        }

        private async Task LogoutAsync()
        {
            bool confirm = await ShowConfirmAsync("התנתקות", "להתנתק מהחשבון?", "כן", "לא");
            if (!confirm)
            {
                return;
            }

            _auth.Logout();
            _scans.ClearCache();
            await Shell.Current.GoToAsync("//LoginPage");
        }
    }
}
