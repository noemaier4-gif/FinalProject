using Microsoft.EntityFrameworkCore;
using VisionLearn.Server.Data;
using VisionLearn.Server.DTOs;
using VisionLearn.Server.Models;

namespace VisionLearn.Server.Services;

public interface IScanService
{
    Task<ScanDetailsDto> CreateScanAsync(int userId, Stream image, string extension);
    Task<List<ScanSummaryDto>> GetScansAsync(int userId, string? search);
    Task<ScanDetailsDto?> GetScanAsync(int userId, int scanId);
    Task<ScanDetailsDto?> UpdateFeedbackAsync(int userId, int scanId, FeedbackRequestDto feedback);
    Task<bool> DeleteScanAsync(int userId, int scanId);
    Task<string?> GetImagePathAsync(int userId, int scanId);
    Task<UserStatsDto> GetStatsAsync(int userId);
}

public class ScanService : IScanService
{
    private readonly AppDbContext _db;
    private readonly IImageClassifier _classifier;
    private readonly IImageStorage _storage;
    private readonly int _topK;

    public ScanService(AppDbContext db, IImageClassifier classifier, IImageStorage storage, IConfiguration config)
    {
        _db = db;
        _classifier = classifier;
        _storage = storage;
        _topK = config.GetValue("Classifier:TopK", 3);
    }

    public async Task<ScanDetailsDto> CreateScanAsync(int userId, Stream image, string extension)
    {
        await using var buffer = new MemoryStream();
        await image.CopyToAsync(buffer);

        buffer.Position = 0;
        var result = _classifier.Classify(buffer, _topK);

        buffer.Position = 0;
        string fileName = await _storage.SaveAsync(buffer, extension);

        var best = result.Predictions[0];
        var scan = new Scan
        {
            UserId = userId,
            ImageFileName = fileName,
            TopLabel = best.Label,
            TopConfidence = best.Confidence,
            InferenceMs = result.ElapsedMs,
            Predictions = result.Predictions.Select(p => new ScanPrediction
            {
                Rank = p.Rank,
                ClassIndex = p.ClassIndex,
                Label = p.Label,
                Confidence = p.Confidence
            }).ToList()
        };

        _db.Scans.Add(scan);
        await _db.SaveChangesAsync();

        return ToDetails(scan);
    }

    public async Task<List<ScanSummaryDto>> GetScansAsync(int userId, string? search)
    {
        var query = _db.Scans.AsNoTracking().Where(s => s.UserId == userId);

        if (!string.IsNullOrWhiteSpace(search))
        {
            string term = search.Trim().ToLower();
            query = query.Where(s => s.TopLabel.ToLower().Contains(term)
                                  || (s.CorrectedLabel != null && s.CorrectedLabel.ToLower().Contains(term)));
        }

        return await query
            .OrderByDescending(s => s.CreatedAt)
            .Select(s => new ScanSummaryDto(s.Id, s.TopLabel, s.TopConfidence, s.IsCorrect, s.CreatedAt))
            .ToListAsync();
    }

    public async Task<ScanDetailsDto?> GetScanAsync(int userId, int scanId)
    {
        var scan = await FindScanAsync(userId, scanId, asNoTracking: true);
        return scan is null ? null : ToDetails(scan);
    }

    public async Task<ScanDetailsDto?> UpdateFeedbackAsync(int userId, int scanId, FeedbackRequestDto feedback)
    {
        var scan = await FindScanAsync(userId, scanId, asNoTracking: false);
        if (scan is null)
        {
            return null;
        }

        scan.IsCorrect = feedback.IsCorrect;
        scan.CorrectedLabel = feedback.IsCorrect ? null : feedback.CorrectedLabel?.Trim();
        await _db.SaveChangesAsync();

        return ToDetails(scan);
    }

    public async Task<bool> DeleteScanAsync(int userId, int scanId)
    {
        var scan = await _db.Scans.SingleOrDefaultAsync(s => s.Id == scanId && s.UserId == userId);
        if (scan is null)
        {
            return false;
        }

        _db.Scans.Remove(scan);
        await _db.SaveChangesAsync();
        _storage.Delete(scan.ImageFileName);
        return true;
    }

    public async Task<string?> GetImagePathAsync(int userId, int scanId)
    {
        string? fileName = await _db.Scans
            .Where(s => s.Id == scanId && s.UserId == userId)
            .Select(s => s.ImageFileName)
            .SingleOrDefaultAsync();

        return fileName is null ? null : _storage.GetFullPath(fileName);
    }

    public async Task<UserStatsDto> GetStatsAsync(int userId)
    {
        var scans = _db.Scans.AsNoTracking().Where(s => s.UserId == userId);

        int total = await scans.CountAsync();
        if (total == 0)
        {
            return new UserStatsDto(0, 0, 0, null, 0, new List<LabelCountDto>());
        }

        int withFeedback = await scans.CountAsync(s => s.IsCorrect != null);
        int correct = await scans.CountAsync(s => s.IsCorrect == true);
        double averageConfidence = await scans.AverageAsync(s => s.TopConfidence);

        var topLabels = await scans
            .GroupBy(s => s.TopLabel)
            .OrderByDescending(g => g.Count())
            .Take(5)
            .Select(g => new LabelCountDto(g.Key, g.Count()))
            .ToListAsync();

        double? accuracy = withFeedback == 0 ? null : (double)correct / withFeedback;

        return new UserStatsDto(total, withFeedback, correct, accuracy, averageConfidence, topLabels);
    }

    private Task<Scan?> FindScanAsync(int userId, int scanId, bool asNoTracking)
    {
        IQueryable<Scan> query = _db.Scans.Include(s => s.Predictions);
        if (asNoTracking)
        {
            query = query.AsNoTracking();
        }
        return query.SingleOrDefaultAsync(s => s.Id == scanId && s.UserId == userId);
    }

    private static ScanDetailsDto ToDetails(Scan scan) => new(
        scan.Id,
        scan.TopLabel,
        scan.TopConfidence,
        scan.InferenceMs,
        scan.IsCorrect,
        scan.CorrectedLabel,
        scan.CreatedAt,
        scan.Predictions
            .OrderBy(p => p.Rank)
            .Select(p => new PredictionDto(p.Rank, p.Label, p.Confidence))
            .ToList());
}
