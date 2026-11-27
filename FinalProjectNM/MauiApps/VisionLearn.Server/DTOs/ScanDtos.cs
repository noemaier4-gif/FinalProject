using System.ComponentModel.DataAnnotations;

namespace VisionLearn.Server.DTOs;

public record PredictionDto(int Rank, string Label, double Confidence);

public record ScanSummaryDto(
    int Id,
    string TopLabel,
    double TopConfidence,
    bool? IsCorrect,
    DateTime CreatedAt);

public record ScanDetailsDto(
    int Id,
    string TopLabel,
    double TopConfidence,
    long InferenceMs,
    bool? IsCorrect,
    string? CorrectedLabel,
    DateTime CreatedAt,
    List<PredictionDto> Predictions);

public class FeedbackRequestDto
{
    [Required]
    public bool IsCorrect { get; set; }

    [MaxLength(100)]
    public string? CorrectedLabel { get; set; }
}
