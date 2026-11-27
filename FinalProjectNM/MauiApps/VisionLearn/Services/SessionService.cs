using System.Text.Json;
using Models;

namespace Services
{
    public class SessionService
    {
        private const string StorageKey = "visionlearn_session";

        public UserSession? Current { get; private set; }

        public bool IsLoggedIn => Current is not null && !Current.IsExpired;

        public async Task SaveAsync(UserSession session)
        {
            Current = session;
            await SecureStorage.Default.SetAsync(StorageKey, JsonSerializer.Serialize(session));
        }

        public async Task<bool> TryRestoreAsync()
        {
            try
            {
                string? json = await SecureStorage.Default.GetAsync(StorageKey);
                if (string.IsNullOrEmpty(json))
                {
                    return false;
                }

                var session = JsonSerializer.Deserialize<UserSession>(json);
                if (session is null || session.IsExpired)
                {
                    Clear();
                    return false;
                }

                Current = session;
                return true;
            }
            catch (Exception)
            {
                Clear();
                return false;
            }
        }

        public void Clear()
        {
            Current = null;
            SecureStorage.Default.Remove(StorageKey);
        }
    }
}
