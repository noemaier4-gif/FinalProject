using VisionLearn;
using System.Collections.ObjectModel;
using Models;
using Services;

namespace ViewModels;

public class AdminViewModel : BaseViewModel
{
    private readonly IDatabaseService _db;
    private User? _selectedUser;

    public ObservableCollection<User> Users { get; } = new ObservableCollection<User>();

    public string DatabasePath => Constants.DatabasePath;

    public User? SelectedUser
    {
        get => _selectedUser;
        set
        {
            _selectedUser = value;
            OnPropertyChanged();
            if (value != null)
            {
                ShowActions(value);
            }
        }
    }

    public AdminViewModel(IDatabaseService db)
    {
        _db = db;
        Title = "ניהול משתמשים";
        Description = "רשימת כל המשתמשים. לחיצה על משתמש פותחת את הפעולות: שינוי תפקיד, חסימה או שחרור, ומחיקה.";
    }

    public async Task LoadAsync()
    {
        IsLoading = true;
        try
        {
            var users = await _db.GetAllUsersAsync();
            Users.Clear();
            foreach (var user in users)
            {
                Users.Add(user);
            }
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async void ShowActions(User user)
    {
        SelectedUser = null;

        if (AppSession.CurrentUser != null && user.Id == AppSession.CurrentUser.Id)
        {
            await ShowAlertAsync("ניהול משתמשים", "אי אפשר לשנות את המשתמש שאתה מחובר איתו", "אישור");
            return;
        }

        string roleAction = user.IsAdmin ? "הפוך למשתמש רשום" : "הפוך למנהל";
        string lockAction = user.IsLocked ? "שחרור חסימה" : "חסימה";

        string action = await Shell.Current.DisplayActionSheetAsync(user.Username, "ביטול", "מחיקה", roleAction, lockAction);

        if (action == roleAction)
        {
            string newRole = user.IsAdmin ? "User" : "Admin";
            await _db.UpdateRoleAsync(user.Id, newRole);
        }
        else if (action == lockAction)
        {
            await _db.SetLockedAsync(user.Id, !user.IsLocked);
        }
        else if (action == "מחיקה")
        {
            bool ok = await ShowConfirmAsync("מחיקה", "למחוק את " + user.Username + "?", "מחק", "ביטול");
            if (!ok)
                return;
            await _db.DeleteUserAsync(user.Id);
        }
        else
        {
            return;
        }

        await LoadAsync();
    }
}
