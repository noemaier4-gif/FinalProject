namespace VisionLearn.Server.Models;

public class Scan
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }

    public string ImageFileName { get; set; } = string.Empty;
    public string TopLabel { get; set; } = string.Empty;
    public double TopConfidence { get; set; }
    public long InferenceMs { get; set; }

    public bool? IsCorrect { get; set; }
    public string? CorrectedLabel { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<ScanPrediction> Predictions { get; set; } = new();
}
