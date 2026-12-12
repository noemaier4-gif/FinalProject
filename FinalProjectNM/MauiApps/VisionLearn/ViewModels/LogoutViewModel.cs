using Models;
using System.Windows.Input;
using Services;

namespace ViewModels;

public class LogoutViewModel : BaseViewModel
{
    public ICommand LogoutCommand { get; }

    public LogoutViewModel()
    {
        Title = "התנתקות";
        Description = "אחרי ההתנתקות תחזרו להיות אורחים, ותוכלו לראות רק את המסכים הכלליים.";
        LogoutCommand = new Command(async () => await LogoutAsync());
    }

    private async Task LogoutAsync()
    {
        AppSession.CurrentUser = null;
        await Shell.Current.GoToAsync("//WelcomePage");
    }
}
