using Models;
using SQLite;

namespace Services
{
    public class DatabaseService
    {
        private static SQLiteAsyncConnection? _db;

        public static string DatabasePath => Path.Combine(FileSystem.AppDataDirectory, "VisionDB.db");

        private static string Now => DateTime.Now.ToString("yyyy-MM-dd HH:mm");

        private async Task<SQLiteAsyncConnection> GetConnectionAsync()
        {
            if (_db != null)
                return _db;

            _db = new SQLiteAsyncConnection(DatabasePath);

            await _db.ExecuteAsync(@"CREATE TABLE IF NOT EXISTS Users (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                FullName TEXT NOT NULL,
                Username TEXT NOT NULL UNIQUE,
                Email TEXT NOT NULL,
                PasswordHash TEXT NOT NULL,
                Role TEXT NOT NULL DEFAULT 'User',
                IsLocked INTEGER NOT NULL DEFAULT 0,
                CreatedAt TEXT NOT NULL)");

            await _db.ExecuteAsync(@"CREATE TABLE IF NOT EXISTS ContactMessages (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL,
                Email TEXT NOT NULL,
                Subject TEXT NOT NULL,
                Message TEXT NOT NULL,
                IsHandled INTEGER NOT NULL DEFAULT 0,
                CreatedAt TEXT NOT NULL)");

            int admins = await _db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM Users WHERE Role = 'Admin'");
            if (admins == 0)
            {
                await _db.ExecuteAsync(
                    "INSERT INTO Users (FullName, Username, Email, PasswordHash, Role, IsLocked, CreatedAt) VALUES (?, ?, ?, ?, 'Admin', 0, ?)",
                    "מנהל המערכת", "admin", "admin@visionlearn.com", PasswordHelper.Hash("Admin123"), Now);
            }

            return _db;
        }

        public async Task<User?> GetUserByUsernameAsync(string username)
        {
            var db = await GetConnectionAsync();
            var users = await db.QueryAsync<User>("SELECT * FROM Users WHERE Username = ?", username);
            return users.FirstOrDefault();
        }

        public async Task<bool> UsernameExistsAsync(string username)
        {
            var db = await GetConnectionAsync();
            int count = await db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM Users WHERE Username = ?", username);
            return count > 0;
        }

        public async Task<int> AddUserAsync(User user)
        {
            var db = await GetConnectionAsync();
            return await db.ExecuteAsync(
                "INSERT INTO Users (FullName, Username, Email, PasswordHash, Role, IsLocked, CreatedAt) VALUES (?, ?, ?, ?, 'User', 0, ?)",
                user.FullName, user.Username, user.Email, user.PasswordHash, Now);
        }

        public async Task<int> UpdateUserDetailsAsync(int id, string fullName, string email)
        {
            var db = await GetConnectionAsync();
            return await db.ExecuteAsync("UPDATE Users SET FullName = ?, Email = ? WHERE Id = ?", fullName, email, id);
        }

        public async Task<int> UpdatePasswordAsync(int id, string passwordHash)
        {
            var db = await GetConnectionAsync();
            return await db.ExecuteAsync("UPDATE Users SET PasswordHash = ? WHERE Id = ?", passwordHash, id);
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            var db = await GetConnectionAsync();
            return await db.QueryAsync<User>("SELECT * FROM Users ORDER BY Role, Username");
        }

        public async Task<int> UpdateRoleAsync(int id, string role)
        {
            var db = await GetConnectionAsync();
            return await db.ExecuteAsync("UPDATE Users SET Role = ? WHERE Id = ?", role, id);
        }

        public async Task<int> SetLockedAsync(int id, bool isLocked)
        {
            var db = await GetConnectionAsync();
            return await db.ExecuteAsync("UPDATE Users SET IsLocked = ? WHERE Id = ?", isLocked ? 1 : 0, id);
        }

        public async Task<int> DeleteUserAsync(int id)
        {
            var db = await GetConnectionAsync();
            return await db.ExecuteAsync("DELETE FROM Users WHERE Id = ?", id);
        }

        public async Task<int> AddMessageAsync(ContactMessage message)
        {
            var db = await GetConnectionAsync();
            return await db.ExecuteAsync(
                "INSERT INTO ContactMessages (Name, Email, Subject, Message, IsHandled, CreatedAt) VALUES (?, ?, ?, ?, 0, ?)",
                message.Name, message.Email, message.Subject, message.Message, Now);
        }

        public async Task<List<ContactMessage>> GetMessagesAsync()
        {
            var db = await GetConnectionAsync();
            return await db.QueryAsync<ContactMessage>("SELECT * FROM ContactMessages ORDER BY IsHandled, Id DESC");
        }

        public async Task<int> MarkMessageHandledAsync(int id)
        {
            var db = await GetConnectionAsync();
            return await db.ExecuteAsync("UPDATE ContactMessages SET IsHandled = 1 WHERE Id = ?", id);
        }

        public async Task<int> DeleteMessageAsync(int id)
        {
            var db = await GetConnectionAsync();
            return await db.ExecuteAsync("DELETE FROM ContactMessages WHERE Id = ?", id);
        }
    }
}
