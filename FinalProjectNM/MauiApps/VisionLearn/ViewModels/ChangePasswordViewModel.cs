using Models;
using System.Windows.Input;
using Services;

namespace ViewModels;

public class ChangePasswordViewModel : BaseViewModel
{
    private readonly IDatabaseService _db;

    private string _oldPassword = "";

    public string OldPassword
    {
        get => _oldPassword;
        set
        {
            if (_oldPassword != value)
            {
                _oldPassword = value;
                OnPropertyChanged();
            }
        }
    }

    private string _newPassword = "";

    public string NewPassword
    {
        get => _newPassword;
        set
        {
            if (_newPassword != value)
            {
                _newPassword = value;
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

    public ICommand ChangeCommand { get; }

    public ChangePasswordViewModel(IDatabaseService db)
    {
        _db = db;
        Title = "שינוי סיסמה";
        ChangeCommand = new Command(async () => await ChangeAsync());
    }

    private async Task ChangeAsync()
    {
        ErrorMessage = "";
        var user = AppSession.CurrentUser;
        if (user == null)
            return;

        if (PasswordHelper.Hash(OldPassword) != user.PasswordHash)
        {
            ErrorMessage = "הסיסמה הנוכחית שגויה";
            return;
        }

        if (!Validator.IsValidPassword(NewPassword))
        {
            ErrorMessage = Validator.PasswordRules;
            return;
        }

        if (NewPassword != ConfirmPassword)
        {
            ErrorMessage = "הסיסמאות החדשות לא זהות";
            return;
        }

        if (NewPassword == OldPassword)
        {
            ErrorMessage = "הסיסמה החדשה צריכה להיות שונה מהנוכחית";
            return;
        }

        string newHash = PasswordHelper.Hash(NewPassword);
        await _db.UpdatePasswordAsync(user.Id, newHash);
        user.PasswordHash = newHash;

        OldPassword = "";
        NewPassword = "";
        ConfirmPassword = "";

        await ShowAlertAsync("שינוי סיסמה", "הסיסמה שונתה בהצלחה", "אישור");
    }
}
