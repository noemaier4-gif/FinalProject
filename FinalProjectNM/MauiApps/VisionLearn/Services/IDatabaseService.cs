using Models;

namespace Services;

public interface IDatabaseService
{
    Task InitializeAsync();

    Task<User?> GetUserAsync(string username);
    Task<bool> RegisterUserAsync(User user);
    Task<User?> ValidateUserAsync(string username, string password);
    Task<bool> DoesUserExistAsync(string username);

    Task<List<User>> GetAllUsersAsync();
    Task<int> UpdateUserDetailsAsync(int id, string fullName, string email);
    Task<int> UpdatePasswordAsync(int id, string passwordHash);
    Task<int> UpdateRoleAsync(int id, string role);
    Task<int> SetLockedAsync(int id, bool isLocked);
    Task<int> DeleteUserAsync(int id);

    Task<List<Scan>> GetScansByUserAsync(int userId, ScanFilterCriteria criteria);
    Task<Scan?> GetScanByIdAsync(int id);
    Task<int> SaveScanAsync(Scan scan);
    Task<int> DeleteScanAsync(Scan scan);
    Task<int> UpdateFeedbackAsync(int scanId, bool isCorrect, string? correctLabel);

    Task<List<Prediction>> GetPredictionsByScanAsync(int scanId);
    Task<int> SavePredictionAsync(Prediction prediction);

    Task<ScanStats> GetScanStatsAsync(int userId);

    Task<List<ContactMessage>> GetMessagesAsync();
    Task<int> AddMessageAsync(ContactMessage message);
    Task<int> MarkMessageHandledAsync(int id);
    Task<int> DeleteMessageAsync(int id);
}
