using Models;
using SQLite;
using VisionLearn;

namespace Services;

public class SQLiteDatabaseService : IDatabaseService
{
    private SQLiteAsyncConnection? _connection;
    private readonly string _databasePath;
    private readonly SQLiteOpenFlags _flags;

    public SQLiteDatabaseService() : this(Constants.DatabasePath, Constants.Flags)
    {
    }

    public SQLiteDatabaseService(string databasePath, SQLiteOpenFlags flags = Constants.Flags)
    {
        _databasePath = databasePath;
        _flags = flags;
    }

    public async Task InitializeAsync()
    {
        if (_connection != null)
            return;

        _connection = new SQLiteAsyncConnection(_databasePath, _flags);

        await _connection.CreateTableAsync<User>();
        await _connection.CreateTableAsync<Scan>();
        await _connection.CreateTableAsync<Prediction>();
        await _connection.CreateTableAsync<ContactMessage>();

        await SeedInitialDataAsync();
    }

    private async Task SeedInitialDataAsync()
    {
        if (_connection == null)
            return;

        int users = await _connection.Table<User>().CountAsync();
        if (users > 0)
            return;

        var admin = new User
        {
            FullName = "מנהל המערכת",
            Username = "admin",
            Email = "admin@visionlearn.com",
            PasswordHash = PasswordHelper.Hash("Admin123"),
            Role = "Admin",
            CreatedAt = DateTime.Now
        };
        await _connection.InsertAsync(admin);

        var scan1 = new Scan
        {
            UserId = admin.Id,
            ImagePath = "sample_dog.jpg",
            TopLabel = "golden retriever",
            TopScore = 0.82,
            IsCorrect = true,
            CreatedAt = DateTime.Now.AddDays(-2)
        };
        await _connection.InsertAsync(scan1);

        await _connection.InsertAsync(new Prediction { ScanId = scan1.Id, Rank = 1, Label = "golden retriever", Score = 0.82 });
        await _connection.InsertAsync(new Prediction { ScanId = scan1.Id, Rank = 2, Label = "labrador retriever", Score = 0.11 });
        await _connection.InsertAsync(new Prediction { ScanId = scan1.Id, Rank = 3, Label = "kuvasz", Score = 0.03 });

        var scan2 = new Scan
        {
            UserId = admin.Id,
            ImagePath = "sample_banana.jpg",
            TopLabel = "banana",
            TopScore = 0.64,
            CreatedAt = DateTime.Now.AddDays(-1)
        };
        await _connection.InsertAsync(scan2);

        await _connection.InsertAsync(new Prediction { ScanId = scan2.Id, Rank = 1, Label = "banana", Score = 0.64 });
        await _connection.InsertAsync(new Prediction { ScanId = scan2.Id, Rank = 2, Label = "lemon", Score = 0.21 });
        await _connection.InsertAsync(new Prediction { ScanId = scan2.Id, Rank = 3, Label = "corn", Score = 0.06 });
    }

    #region משתמשים

    public async Task<User?> GetUserAsync(string username)
    {
        await InitializeAsync();
        string name = username.Trim().ToLower();
        return await _connection!.Table<User>()
            .Where(u => u.Username == name)
            .FirstOrDefaultAsync();
    }

    public async Task<bool> DoesUserExistAsync(string username)
    {
        await InitializeAsync();
        string name = username.Trim().ToLower();
        int count = await _connection!.Table<User>()
            .Where(u => u.Username == name)
            .CountAsync();
        return count > 0;
    }

    public async Task<bool> RegisterUserAsync(User user)
    {
        await InitializeAsync();

        bool exists = await DoesUserExistAsync(user.Username);
        if (exists)
            return false;

        user.Username = user.Username.Trim().ToLower();
        user.Role = "User";
        user.IsLocked = false;
        user.CreatedAt = DateTime.Now;

        int result = await _connection!.InsertAsync(user);
        return result > 0;
    }

    public async Task<User?> ValidateUserAsync(string username, string password)
    {
        await InitializeAsync();
        string name = username.Trim().ToLower();
        string hash = PasswordHelper.Hash(password);
        return await _connection!.Table<User>()
            .Where(u => u.Username == name && u.PasswordHash == hash)
            .FirstOrDefaultAsync();
    }

    public async Task<List<User>> GetAllUsersAsync()
    {
        await InitializeAsync();
        return await _connection!.QueryAsync<User>("SELECT * FROM Users ORDER BY Role, Username");
    }

    public async Task<int> UpdateUserDetailsAsync(int id, string fullName, string email)
    {
        await InitializeAsync();
        return await _connection!.ExecuteAsync("UPDATE Users SET FullName = ?, Email = ? WHERE Id = ?", fullName, email, id);
    }

    public async Task<int> UpdatePasswordAsync(int id, string passwordHash)
    {
        await InitializeAsync();
        return await _connection!.ExecuteAsync("UPDATE Users SET PasswordHash = ? WHERE Id = ?", passwordHash, id);
    }

    public async Task<int> UpdateRoleAsync(int id, string role)
    {
        await InitializeAsync();
        return await _connection!.ExecuteAsync("UPDATE Users SET Role = ? WHERE Id = ?", role, id);
    }

    public async Task<int> SetLockedAsync(int id, bool isLocked)
    {
        await InitializeAsync();
        return await _connection!.ExecuteAsync("UPDATE Users SET IsLocked = ? WHERE Id = ?", isLocked, id);
    }

    public async Task<int> DeleteUserAsync(int id)
    {
        await InitializeAsync();
        await _connection!.ExecuteAsync("DELETE FROM Predictions WHERE ScanId IN (SELECT Id FROM Scans WHERE UserId = ?)", id);
        await _connection!.ExecuteAsync("DELETE FROM Scans WHERE UserId = ?", id);
        return await _connection!.ExecuteAsync("DELETE FROM Users WHERE Id = ?", id);
    }

    #endregion

    #region זיהויים והשערות

    public async Task<List<Scan>> GetScansByUserAsync(int userId, ScanFilterCriteria criteria)
    {
        await InitializeAsync();
        var scans = await _connection!.Table<Scan>()
            .Where(s => s.UserId == userId)
            .ToListAsync();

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

    public async Task<Scan?> GetScanByIdAsync(int id)
    {
        await InitializeAsync();
        return await _connection!.Table<Scan>()
            .Where(s => s.Id == id)
            .FirstOrDefaultAsync();
    }

    public async Task<int> SaveScanAsync(Scan scan)
    {
        await InitializeAsync();
        if (scan.Id != 0)
            return await _connection!.UpdateAsync(scan);

        scan.CreatedAt = DateTime.Now;
        return await _connection!.InsertAsync(scan);
    }

    public async Task<int> DeleteScanAsync(Scan scan)
    {
        await InitializeAsync();
        await _connection!.Table<Prediction>()
            .Where(p => p.ScanId == scan.Id)
            .DeleteAsync();
        return await _connection!.DeleteAsync(scan);
    }

    public async Task<int> UpdateFeedbackAsync(int scanId, bool isCorrect, string? correctLabel)
    {
        await InitializeAsync();
        return await _connection!.ExecuteAsync("UPDATE Scans SET IsCorrect = ?, CorrectLabel = ? WHERE Id = ?", isCorrect, correctLabel, scanId);
    }

    public async Task<List<Prediction>> GetPredictionsByScanAsync(int scanId)
    {
        await InitializeAsync();
        return await _connection!.Table<Prediction>()
            .Where(p => p.ScanId == scanId)
            .OrderBy(p => p.Rank)
            .ToListAsync();
    }

    public async Task<int> SavePredictionAsync(Prediction prediction)
    {
        await InitializeAsync();
        if (prediction.Id != 0)
            return await _connection!.UpdateAsync(prediction);
        return await _connection!.InsertAsync(prediction);
    }

    public async Task<ScanStats> GetScanStatsAsync(int userId)
    {
        await InitializeAsync();
        var stats = new ScanStats();

        stats.TotalScans = await _connection!.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM Scans WHERE UserId = ?", userId);
        if (stats.TotalScans == 0)
            return stats;

        stats.CorrectScans = await _connection!.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM Scans WHERE UserId = ? AND IsCorrect = 1", userId);
        stats.WrongScans = await _connection!.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM Scans WHERE UserId = ? AND IsCorrect = 0", userId);
        stats.AverageScore = await _connection!.ExecuteScalarAsync<double>(
            "SELECT AVG(TopScore) FROM Scans WHERE UserId = ?", userId);
        stats.MostCommonLabel = await _connection!.ExecuteScalarAsync<string>(
            "SELECT TopLabel FROM Scans WHERE UserId = ? GROUP BY TopLabel ORDER BY COUNT(*) DESC LIMIT 1", userId) ?? "";

        return stats;
    }

    #endregion

    #region פניות

    public async Task<List<ContactMessage>> GetMessagesAsync()
    {
        await InitializeAsync();
        return await _connection!.QueryAsync<ContactMessage>("SELECT * FROM ContactMessages ORDER BY IsHandled, Id DESC");
    }

    public async Task<int> AddMessageAsync(ContactMessage message)
    {
        await InitializeAsync();
        message.IsHandled = false;
        message.CreatedAt = DateTime.Now;
        return await _connection!.InsertAsync(message);
    }

    public async Task<int> MarkMessageHandledAsync(int id)
    {
        await InitializeAsync();
        return await _connection!.ExecuteAsync("UPDATE ContactMessages SET IsHandled = 1 WHERE Id = ?", id);
    }

    public async Task<int> DeleteMessageAsync(int id)
    {
        await InitializeAsync();
        return await _connection!.ExecuteAsync("DELETE FROM ContactMessages WHERE Id = ?", id);
    }

    #endregion
}
