namespace Models
{
    public class ScanDetails
    {
        public int Id { get; set; }
        public string TopLabel { get; set; } = string.Empty;
        public double TopConfidence { get; set; }
        public long InferenceMs { get; set; }
        public bool? IsCorrect { get; set; }
        public string? CorrectedLabel { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<Prediction> Predictions { get; set; } = new();

        public string DisplayLabel => LabelFormatter.Pretty(TopLabel);
        public string ConfidenceText => LabelFormatter.Percent(TopConfidence);
        public string DateText => CreatedAt.ToLocalTime().ToString("dd/MM/yyyy HH:mm");
        public bool IsUncertain => TopConfidence < VisionLearn.AppConfig.LowConfidenceThreshold;
    }
}
