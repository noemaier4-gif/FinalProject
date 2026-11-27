namespace VisionLearn.Server.DTOs;

public record LabelCountDto(string Label, int Count);

public record UserStatsDto(
    int TotalScans,
    int ScansWithFeedback,
    int CorrectScans,
    double? Accuracy,
    double AverageConfidence,
    List<LabelCountDto> TopLabels);
