using Models;

namespace Services
{
    public class AuthService
    {
        private readonly ApiClient _api;
        private readonly SessionService _session;

        public AuthService(ApiClient api, SessionService session)
        {
            _api = api;
            _session = session;
        }

        public async Task LoginAsync(string username, string password)
        {
            var session = await _api.PostAsync<LoginRequest, UserSession>(
                "api/auth/login", new LoginRequest(username.Trim(), password));
            await _session.SaveAsync(session);
        }

        public async Task RegisterAsync(string username, string password)
        {
            var session = await _api.PostAsync<RegisterRequest, UserSession>(
                "api/auth/register", new RegisterRequest(username.Trim(), password));
            await _session.SaveAsync(session);
        }

        public Task<bool> TryAutoLoginAsync() => _session.TryRestoreAsync();

        public void Logout() => _session.Clear();
    }
}
