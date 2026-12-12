using Models;
using SQLite;
using VisionLearn;

namespace Services
{
    public class DatabaseService
    {
        private static SQLiteAsyncConnection? _db;

        public static string DatabasePath => Constants.DatabasePath;

        private async Task<SQLiteAsyncConnection> GetConnectionAsync()
        {
            if (_db != null)
                return _db;

            _db = new SQLiteAsyncConnection(Constants.DatabasePath, Constants.Flags, false);

            await _db.CreateTableAsync<User>();
            await _db.CreateTableAsync<Scan>();
            await _db.CreateTableAsync<Prediction>();
            await _db.CreateTableAsync<ContactMessage>();

            await SeedAdminAsync(_db);

            return _db;
        }

        private async Task SeedAdminAsync(SQLiteAsyncConnection db)
        {
            int admins = await db.Table<User>().Where(u => u.Role == "Admin").CountAsync();
            if (admins > 0)
                return;

            var admin = new User
            {
                FullName = "מנהל המערכת",
                Username = "admin",
                Email = "admin@visionlearn.com",
                PasswordHash = PasswordHelper.Hash("Admin123"),
                Role = "Admin"
            };
            await db.InsertAsync(admin);
        }

        public async Task<AuthResult> LoginAsync(string username, string password)
        {
            var user = await GetUserByUsernameAsync(username);

            if (user == null || user.PasswordHash != PasswordHelper.Hash(password))
            {
                return new AuthResult { IsSuccess = false, ErrorMessage = "שם משתמש או סיסמה שגויים" };
            }

            if (user.IsLocked)
            {
                return new AuthResult { IsSuccess = false, ErrorMessage = "המשתמש חסום. אפשר לפנות למנהל דרך מסך צור קשר" };
            }

            return new AuthResult { IsSuccess = true, AuthenticatedUser = user };
        }

        public async Task<User?> GetUserByUsernameAsync(string username)
        {
            var db = await GetConnectionAsync();
            return await db.Table<User>().Where(u => u.Username == username).FirstOrDefaultAsync();
        }

        public async Task<bool> UsernameExistsAsync(string username)
        {
            var db = await GetConnectionAsync();
            int count = await db.Table<User>().Where(u => u.Username == username).CountAsync();
            return count > 0;
        }

        public async Task<int> AddUserAsync(User user)
        {
            var db = await GetConnectionAsync();
            user.Role = "User";
            user.IsLocked = false;
            user.CreatedAt = DateTime.Now;
            return await db.InsertAsync(user);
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
            return await db.ExecuteAsync("UPDATE Users SET IsLocked = ? WHERE Id = ?", isLocked, id);
        }

        public async Task<int> DeleteUserAsync(int id)
        {
            var db = await GetConnectionAsync();
            await db.ExecuteAsync("DELETE FROM Predictions WHERE ScanId IN (SELECT Id FROM Scans WHERE UserId = ?)", id);
            await db.ExecuteAsync("DELETE FROM Scans WHERE UserId = ?", id);
            return await db.ExecuteAsync("DELETE FROM Users WHERE Id = ?", id);
        }

        public async Task<int> AddScanAsync(Scan scan, List<Prediction> predictions)
        {
            var db = await GetConnectionAsync();
            scan.CreatedAt = DateTime.Now;
            await db.InsertAsync(scan);

            foreach (var prediction in predictions)
            {
                prediction.ScanId = scan.Id;
                await db.InsertAsync(prediction);
            }

            return scan.Id;
        }

        public async Task<List<Scan>> GetUserScansAsync(int userId, ScanFilterCriteria criteria)
        {
            var db = await GetConnectionAsync();
            var scans = await db.Table<Scan>().Where(s => s.UserId == userId).ToListAsync();

            if (criteria.SearchText != "")
            {
                string text = criteria.SearchText.ToLower();
                scans = scans.Where(s => s.TopLabel.ToLower().Contains(text)).ToList();
            }

            if (criteria.OnlyWithoutFeedback)
            {
                scans = scans.Where(s => s.IsCorrect == null).ToList();
            }

            switch (criteria.SortBy)
            {
                case ScanSortOption.OldestFirst:
                    return scans.OrderBy(s => s.CreatedAt).ToList();
                case ScanSortOption.HighestScore:
                    return scans.OrderByDescending(s => s.TopScore).ToList();
                case ScanSortOption.Alphabetical:
                    return scans.OrderBy(s => s.TopLabel).ToList();
                default:
                    return scans.OrderByDescending(s => s.CreatedAt).ToList();
            }
        }

        public async Task<Scan?> GetScanAsync(int id)
        {
            var db = await GetConnectionAsync();
            return await db.Table<Scan>().Where(s => s.Id == id).FirstOrDefaultAsync();
        }

        public async Task<List<Prediction>> GetPredictionsAsync(int scanId)
        {
            var db = await GetConnectionAsync();
            return await db.QueryAsync<Prediction>("SELECT * FROM Predictions WHERE ScanId = ? ORDER BY Rank", scanId);
        }

        public async Task<int> UpdateFeedbackAsync(int scanId, bool isCorrect, string? correctLabel)
        {
            var db = await GetConnectionAsync();
            return await db.ExecuteAsync("UPDATE Scans SET IsCorrect = ?, CorrectLabel = ? WHERE Id = ?", isCorrect, correctLabel, scanId);
        }

        public async Task<int> DeleteScanAsync(int id)
        {
            var db = await GetConnectionAsync();
            await db.ExecuteAsync("DELETE FROM Predictions WHERE ScanId = ?", id);
            return await db.ExecuteAsync("DELETE FROM Scans WHERE Id = ?", id);
        }

        public async Task<ScanStats> GetStatsAsync(int userId)
        {
            var db = await GetConnectionAsync();
            var stats = new ScanStats();

            stats.TotalScans = await db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM Scans WHERE UserId = ?", userId);
            if (stats.TotalScans == 0)
                return stats;

            stats.CorrectScans = await db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM Scans WHERE UserId = ? AND IsCorrect = 1", userId);
            stats.WrongScans = await db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM Scans WHERE UserId = ? AND IsCorrect = 0", userId);
            stats.AverageScore = await db.ExecuteScalarAsync<double>("SELECT AVG(TopScore) FROM Scans WHERE UserId = ?", userId);
            stats.MostCommonLabel = await db.ExecuteScalarAsync<string>(
                "SELECT TopLabel FROM Scans WHERE UserId = ? GROUP BY TopLabel ORDER BY COUNT(*) DESC LIMIT 1", userId) ?? "";

            return stats;
        }

        public async Task<int> AddMessageAsync(ContactMessage message)
        {
            var db = await GetConnectionAsync();
            message.IsHandled = false;
            message.CreatedAt = DateTime.Now;
            return await db.InsertAsync(message);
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
