using System.Windows.Input;
using Models;
using Services;

namespace ViewModels;

public class RegisterViewModel : BaseViewModel
{
    private readonly IDatabaseService _db;

    private string _fullName = "";

    public string FullName
    {
        get => _fullName;
        set
        {
            if (_fullName != value)
            {
                _fullName = value;
                OnPropertyChanged();
            }
        }
    }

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

    private string _email = "";

    public string Email
    {
        get => _email;
        set
        {
            if (_email != value)
            {
                _email = value;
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

    private string _confirmPassword = "";

    public string ConfirmPassword
    {
        get => _confirmPassword;
        set
        {
            if (_confirmPassword != value)
            {
                _confirmPassword = value;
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

    public string PasswordRules => Validator.PasswordRules;

    public ICommand RegisterCommand { get; }

    public RegisterViewModel(IDatabaseService db)
    {
        _db = db;
        Title = "הרשמה";
        RegisterCommand = new Command(async () => await RegisterAsync());
    }

    private string Validate()
    {
        if (string.IsNullOrWhiteSpace(FullName))
            return "צריך למלא שם מלא";
        if (!Validator.IsValidUsername(Username.Trim()))
            return "שם משתמש: 3-20 תווים, אותיות באנגלית, ספרות או _";
        if (!Validator.IsValidEmail(Email.Trim()))
            return "כתובת המייל לא תקינה";
        if (!Validator.IsValidPassword(Password))
            return Validator.PasswordRules;
        if (Password != ConfirmPassword)
            return "הסיסמאות לא זהות";
        return "";
    }

    private async Task RegisterAsync()
    {
        ErrorMessage = Validate();
        if (ErrorMessage != "")
        {
            return;
        }

        IsLoading = true;
        try
        {
            if (await _db.DoesUserExistAsync(Username))
            {
                ErrorMessage = "שם המשתמש כבר תפוס";
                return;
            }

            var user = new User
            {
                FullName = FullName.Trim(),
                Username = Username.Trim(),
                Email = Email.Trim(),
                PasswordHash = PasswordHelper.Hash(Password)
            };

            bool saved = await _db.RegisterUserAsync(user);
            if (!saved)
            {
                ErrorMessage = "ההרשמה נכשלה, נסו שוב";
                return;
            }

            AppSession.CurrentUser = user;

            FullName = "";
            Username = "";
            Email = "";
            Password = "";
            ConfirmPassword = "";

            await ShowAlertAsync("הרשמה", "ההרשמה הצליחה!", "אישור");
            await Shell.Current.GoToAsync("//WelcomePage");
        }
        finally
        {
            IsLoading = false;
        }
    }
}
