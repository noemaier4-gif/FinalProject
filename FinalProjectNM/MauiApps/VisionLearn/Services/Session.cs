using Models;

namespace Services
{
    public static class Session
    {
        private static User? _currentUser;

        public static event Action? Changed;

        public static User? CurrentUser
        {
            get => _currentUser;
            set
            {
                _currentUser = value;
                Changed?.Invoke();
            }
        }

        public static bool IsLoggedIn => CurrentUser != null;

        public static bool IsAdmin => CurrentUser != null && CurrentUser.IsAdmin;
    }
}
