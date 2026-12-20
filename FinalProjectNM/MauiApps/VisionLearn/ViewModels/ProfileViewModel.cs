using Models;
using System.Windows.Input;
using Services;

namespace ViewModels;

public class ProfileViewModel : BaseViewModel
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

    public string Username => AppSession.CurrentUser?.Username ?? "";

    public string RoleText => AppSession.CurrentUser?.RoleText ?? "";

    public ICommand SaveCommand { get; }
    public ICommand GoToChangePasswordCommand { get; }

    public ProfileViewModel(IDatabaseService db)
    {
        _db = db;
        Title = "עדכון פרטים";
        SaveCommand = new Command(async () => await SaveAsync());
        GoToChangePasswordCommand = new Command(async () => await Shell.Current.GoToAsync("//ChangePasswordPage"));
    }

    public void Load()
    {
        if (AppSession.CurrentUser == null)
            return;

        FullName = AppSession.CurrentUser.FullName;
        Email = AppSession.CurrentUser.Email;
        ErrorMessage = "";
        OnPropertyChanged(nameof(Username));
        OnPropertyChanged(nameof(RoleText));
    }

    private async Task SaveAsync()
    {
        ErrorMessage = "";

        if (AppSession.CurrentUser == null)
            return;

        if (string.IsNullOrWhiteSpace(FullName))
        {
            ErrorMessage = "צריך למלא שם מלא";
            return;
        }

        if (!Validator.IsValidEmail(Email.Trim()))
        {
            ErrorMessage = "כתובת המייל לא תקינה";
            return;
        }

        await _db.UpdateUserDetailsAsync(AppSession.CurrentUser.Id, FullName.Trim(), Email.Trim());

        var user = AppSession.CurrentUser;
        user.FullName = FullName.Trim();
        user.Email = Email.Trim();
        AppSession.CurrentUser = user;

        await ShowAlertAsync("עדכון פרטים", "הפרטים נשמרו", "אישור");
    }
}
