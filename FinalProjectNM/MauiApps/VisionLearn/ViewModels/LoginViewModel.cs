using Models;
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
            AuthResult result = await _db.LoginAsync(Username.Trim().ToLower(), Password);

            if (!result.IsSuccess)
            {
                ErrorMessage = result.ErrorMessage;
                return;
            }

            AppSession.CurrentUser = result.AuthenticatedUser;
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
