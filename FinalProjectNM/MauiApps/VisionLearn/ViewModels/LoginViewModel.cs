using System.Windows.Input;
using Services;

namespace ViewModels;

public class LoginViewModel : BaseViewModel
{
    private readonly DatabaseService _db;

    private string _username = "";

    public string Username
    {
        get => _username;
        set
        {
            if (_username != value)
            {
                _username = value;
                OnPropertyChanged();
            }
        }
    }

    private string _password = "";

    public string Password
    {
        get => _password;
        set
        {
            if (_password != value)
            {
                _password = value;
                OnPropertyChanged();
            }
        }
    }

    private string _errorMessage = "";

    public string ErrorMessage
    {
        get => _errorMessage;
        set
        {
            if (_errorMessage != value)
            {
                _errorMessage = value;
                OnPropertyChanged();
            }
        }
    }

    public ICommand LoginCommand { get; }
    public ICommand GoToRegisterCommand { get; }

    public LoginViewModel(DatabaseService db)
    {
        _db = db;
        Title = "התחברות";
        LoginCommand = new Command(async () => await LoginAsync());
        GoToRegisterCommand = new Command(async () => await Shell.Current.GoToAsync("//RegisterPage"));
    }

    private async Task LoginAsync()
    {
        ErrorMessage = "";

        if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "צריך למלא שם משתמש וסיסמה";
            return;
        }

        IsLoading = true;
        try
        {
            var user = await _db.GetUserByUsernameAsync(Username.Trim().ToLower());

            if (user == null || user.PasswordHash != PasswordHelper.Hash(Password))
            {
                ErrorMessage = "שם משתמש או סיסמה שגויים";
                return;
            }

            if (user.IsLocked)
            {
                ErrorMessage = "המשתמש חסום. אפשר לפנות למנהל דרך מסך צור קשר";
                return;
            }

            Session.CurrentUser = user;
            Username = "";
            Password = "";
            await Shell.Current.GoToAsync("//WelcomePage");
        }
        finally
        {
            IsLoading = false;
        }
    }
}
