using Microsoft.Extensions.Logging;
using Services;
using ViewModels;
using Views;

namespace VisionLearn
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            builder.Services.AddSingleton<IDatabaseService, SQLiteDatabaseService>();

            builder.Services.AddTransient<WelcomeViewModel>();
            builder.Services.AddTransient<WelcomePage>();
            builder.Services.AddTransient<AboutViewModel>();
            builder.Services.AddTransient<AboutPage>();
            builder.Services.AddTransient<TipsViewModel>();
            builder.Services.AddTransient<TipsPage>();
            builder.Services.AddTransient<ContactViewModel>();
            builder.Services.AddTransient<ContactPage>();
            builder.Services.AddTransient<LoginViewModel>();
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<RegisterViewModel>();
            builder.Services.AddTransient<RegisterPage>();
            builder.Services.AddTransient<ClassifyViewModel>();
            builder.Services.AddTransient<ClassifyPage>();
            builder.Services.AddTransient<HistoryViewModel>();
            builder.Services.AddTransient<HistoryPage>();
            builder.Services.AddTransient<ScanDetailsViewModel>();
            builder.Services.AddTransient<ScanDetailsPage>();
            builder.Services.AddTransient<ProfileViewModel>();
            builder.Services.AddTransient<ProfilePage>();
            builder.Services.AddTransient<ChangePasswordViewModel>();
            builder.Services.AddTransient<ChangePasswordPage>();
            builder.Services.AddTransient<AdminViewModel>();
            builder.Services.AddTransient<AdminPage>();
            builder.Services.AddTransient<MessagesViewModel>();
            builder.Services.AddTransient<MessagesPage>();
            builder.Services.AddTransient<LogoutViewModel>();
            builder.Services.AddTransient<LogoutPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
