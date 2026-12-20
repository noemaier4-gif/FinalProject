using System.Collections.ObjectModel;
using Models;
using Services;

namespace ViewModels;

public class MessagesViewModel : BaseViewModel
{
    private readonly IDatabaseService _db;
    private ContactMessage? _selectedMessage;

    public ObservableCollection<ContactMessage> Messages { get; } = new ObservableCollection<ContactMessage>();

    public ContactMessage? SelectedMessage
    {
        get => _selectedMessage;
        set
        {
            _selectedMessage = value;
            OnPropertyChanged();
            if (value != null)
            {
                ShowActions(value);
            }
        }
    }

    public MessagesViewModel(IDatabaseService db)
    {
        _db = db;
        Title = "פניות";
        Description = "הפניות שנשלחו ממסך צור קשר. לחיצה על פנייה מציגה אותה ומאפשרת לסמן שטופלה או למחוק.";
    }

    public async Task LoadAsync()
    {
        IsLoading = true;
        try
        {
            var messages = await _db.GetMessagesAsync();
            Messages.Clear();
            foreach (var message in messages)
            {
                Messages.Add(message);
            }
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async void ShowActions(ContactMessage message)
    {
        SelectedMessage = null;

        await ShowAlertAsync(message.Subject, message.Message + "\n\n" + message.Name + " | " + message.Email, "סגור");

        string action = await Shell.Current.DisplayActionSheetAsync("מה לעשות עם הפנייה?", "ביטול", "מחיקה", "סמן שטופלה");

        if (action == "סמן שטופלה")
        {
            await _db.MarkMessageHandledAsync(message.Id);
        }
        else if (action == "מחיקה")
        {
            await _db.DeleteMessageAsync(message.Id);
        }
        else
        {
            return;
        }

        await LoadAsync();
    }
}
