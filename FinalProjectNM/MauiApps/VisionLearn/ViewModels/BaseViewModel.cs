using System.ComponentModel;
using System.Runtime.CompilerServices;
using Services;

namespace ViewModels
{
    public abstract class BaseViewModel : INotifyPropertyChanged
    {
        private bool _isLoading;
        private string _title = string.Empty;

        public event PropertyChangedEventHandler? PropertyChanged;

        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                if (SetProperty(ref _isLoading, value))
                {
                    OnPropertyChanged(nameof(IsNotLoading));
                }
            }
        }

        public bool IsNotLoading => !IsLoading;

        public string Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }

        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
            {
                return false;
            }

            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected async Task RunBusyAsync(Func<Task> action)
        {
            if (IsLoading)
            {
                return;
            }

            IsLoading = true;
            try
            {
                await action();
            }
            catch (ApiException ex) when (ex.IsUnauthorized)
            {
                await ShowAlertAsync("החיבור פג", "צריך להתחבר מחדש", "אישור");
                await Shell.Current.GoToAsync("//LoginPage");
            }
            catch (ApiException ex)
            {
                await ShowAlertAsync("שגיאה", ex.Message, "אישור");
            }
            catch (PermissionException ex)
            {
                await ShowAlertAsync("הרשאות", ex.Message, "אישור");
            }
            finally
            {
                IsLoading = false;
            }
        }

        protected static async Task ShowAlertAsync(string title, string message, string cancel)
        {
            if (Shell.Current != null)
            {
                await Shell.Current.DisplayAlertAsync(title, message, cancel);
            }
        }

        protected static async Task<bool> ShowConfirmAsync(string title, string message, string accept, string cancel)
        {
            if (Shell.Current != null)
            {
                return await Shell.Current.DisplayAlertAsync(title, message, accept, cancel);
            }
            return false;
        }
    }
}
