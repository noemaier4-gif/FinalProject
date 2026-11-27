using System.Text.RegularExpressions;
using System.Windows.Input;
using Services;

namespace ViewModels
{
    public partial class RegisterViewModel : BaseViewModel
    {
        private readonly AuthService _auth;
        private string _username = string.Empty;
        private string _password = string.Empty;
        private string _confirmPassword = string.Empty;
        private string _errorMessage = string.Empty;

        public string Username
        {
            get => _username;
            set => SetProperty(ref _username, value);
        }

        public string Password
        {
            get => _password;
            set => SetProperty(ref _password, value);
        }

        public string ConfirmPassword
        {
            get => _confirmPassword;
            set => SetProperty(ref _confirmPassword, value);
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                if (SetProperty(ref _errorMessage, value))
                {
                    OnPropertyChanged(nameof(HasError));
                }
            }
        }

        public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

        public ICommand RegisterCommand { get; }
        public ICommand BackCommand { get; }

        public RegisterViewModel(AuthService auth)
        {
            _auth = auth;
            Title = "הרשמה";
            RegisterCommand = new Command(async () => await RegisterAsync());
            BackCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
        }

        private async Task RegisterAsync()
        {
            ErrorMessage = Validate();
            if (HasError)
            {
                return;
            }

            IsLoading = true;
            try
            {
                await _auth.RegisterAsync(Username, Password);
                await Shell.Current.GoToAsync("//ClassifyPage");
            }
            catch (ApiException ex)
            {
                ErrorMessage = ex.Message;
            }
            finally
            {
                IsLoading = false;
            }
        }

        private string Validate()
        {
            if (!UsernameRegex().IsMatch(Username.Trim()))
            {
                return "שם משתמש: 3-20 תווים, אותיות באנגלית, ספרות או _";
            }

            if (Password.Length < 8 || !Password.Any(char.IsLetter) || !Password.Any(char.IsDigit))
            {
                return "סיסמה: לפחות 8 תווים, עם אות וספרה";
            }

            if (Password != ConfirmPassword)
            {
                return "הסיסמאות לא זהות";
            }

            return string.Empty;
        }

        [GeneratedRegex("^[a-zA-Z0-9_]{3,20}$")]
        private static partial Regex UsernameRegex();
    }
}
