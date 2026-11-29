using Services;

namespace ViewModels;

public class AppShellViewModel : BaseViewModel
{
    public bool IsGuest => !Session.IsLoggedIn;

    public bool IsLoggedIn => Session.IsLoggedIn;

    public bool IsAdmin => Session.IsAdmin;

    public string HeaderText
    {
        get
        {
            if (Session.CurrentUser == null)
                return "שלום אורח";
            return "שלום " + Session.CurrentUser.FullName;
        }
    }

    public AppShellViewModel()
    {
        Session.Changed += OnSessionChanged;
    }

    private void OnSessionChanged()
    {
        OnPropertyChanged(nameof(IsGuest));
        OnPropertyChanged(nameof(IsLoggedIn));
        OnPropertyChanged(nameof(IsAdmin));
        OnPropertyChanged(nameof(HeaderText));
    }
}
