using Models;
using Services;

namespace ViewModels;

public class AppShellViewModel : BaseViewModel
{
    public bool IsGuest => !AppSession.IsLoggedIn;

    public bool IsLoggedIn => AppSession.IsLoggedIn;

    public bool IsAdmin => AppSession.IsAdmin;

    public string HeaderText
    {
        get
        {
            if (AppSession.CurrentUser == null)
                return "שלום אורח";
            return "שלום " + AppSession.CurrentUser.FullName;
        }
    }

    public AppShellViewModel()
    {
        AppSession.Changed += OnSessionChanged;
    }

    private void OnSessionChanged()
    {
        OnPropertyChanged(nameof(IsGuest));
        OnPropertyChanged(nameof(IsLoggedIn));
        OnPropertyChanged(nameof(IsAdmin));
        OnPropertyChanged(nameof(HeaderText));
    }
}
