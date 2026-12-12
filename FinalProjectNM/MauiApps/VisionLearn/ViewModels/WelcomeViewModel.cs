using Models;
using System.Windows.Input;
using Services;

namespace ViewModels;

public class WelcomeViewModel : BaseViewModel
{
    public string WelcomeText
    {
        get
        {
            if (AppSession.CurrentUser == null)
                return "ברוכים הבאים ל-VisionLearn!";
            return "שלום " + AppSession.CurrentUser.FullName + ", טוב לראות אותך!";
        }
    }

    public bool IsGuest => !AppSession.IsLoggedIn;

    public bool IsLoggedIn => AppSession.IsLoggedIn;

    public ICommand GoToLoginCommand { get; }
    public ICommand GoToRegisterCommand { get; }
    public ICommand GoToClassifyCommand { get; }

    public WelcomeViewModel()
    {
        Title = "ברוכים הבאים";
        Description = "VisionLearn היא אפליקציה שמזהה מה יש בתמונה בעזרת בינה מלאכותית. מצלמים או בוחרים תמונה, והאפליקציה מציגה את שלוש התשובות הכי סבירות עם אחוז הביטחון.";
        GoToLoginCommand = new Command(async () => await Shell.Current.GoToAsync("//LoginPage"));
        GoToRegisterCommand = new Command(async () => await Shell.Current.GoToAsync("//RegisterPage"));
        GoToClassifyCommand = new Command(async () => await Shell.Current.GoToAsync("//ClassifyPage"));
    }

    public void Refresh()
    {
        OnPropertyChanged(nameof(WelcomeText));
        OnPropertyChanged(nameof(IsGuest));
        OnPropertyChanged(nameof(IsLoggedIn));
    }
}
