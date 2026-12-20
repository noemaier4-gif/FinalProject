using System.Windows.Input;
using Models;
using Services;

namespace ViewModels;

public class ContactViewModel : BaseViewModel
{
    private readonly IDatabaseService _db;

    private string _name = "";

    public string Name
    {
        get => _name;
        set
        {
            if (_name != value)
            {
                _name = value;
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

    private string _subject = "";

    public string Subject
    {
        get => _subject;
        set
        {
            if (_subject != value)
            {
                _subject = value;
                OnPropertyChanged();
            }
        }
    }

    private string _message = "";

    public string Message
    {
        get => _message;
        set
        {
            if (_message != value)
            {
                _message = value;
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

    public ICommand SendCommand { get; }

    public ContactViewModel(IDatabaseService db)
    {
        _db = db;
        Title = "צור קשר";
        Description = "יש שאלה, הצעה או בעיה? כתבו לנו והמנהל יקרא את הפנייה.";
        SendCommand = new Command(async () => await SendAsync());
    }

    public void Load()
    {
        if (AppSession.CurrentUser != null && Name == "" && Email == "")
        {
            Name = AppSession.CurrentUser.FullName;
            Email = AppSession.CurrentUser.Email;
        }
    }

    private async Task SendAsync()
    {
        ErrorMessage = "";

        if (string.IsNullOrWhiteSpace(Name))
        {
            ErrorMessage = "צריך למלא שם";
            return;
        }

        if (!Validator.IsValidEmail(Email.Trim()))
        {
            ErrorMessage = "כתובת המייל לא תקינה";
            return;
        }

        if (string.IsNullOrWhiteSpace(Subject))
        {
            ErrorMessage = "צריך למלא נושא";
            return;
        }

        if (Message.Trim().Length < 10)
        {
            ErrorMessage = "ההודעה צריכה להיות לפחות 10 תווים";
            return;
        }

        var message = new ContactMessage
        {
            Name = Name.Trim(),
            Email = Email.Trim(),
            Subject = Subject.Trim(),
            Message = Message.Trim()
        };
        await _db.AddMessageAsync(message);

        Subject = "";
        Message = "";
        await ShowAlertAsync("צור קשר", "הפנייה נשלחה, תודה!", "אישור");
    }
}
