namespace Models
{
    public class LabelCount
    {
        public string Label { get; set; } = string.Empty;
        public int Count { get; set; }

        public string DisplayLabel => LabelFormatter.Pretty(Label);
    }

    public class UserStats
    {
        public int TotalScans { get; set; }
        public int ScansWithFeedback { get; set; }
        public int CorrectScans { get; set; }
        public double? Accuracy { get; set; }
        public double AverageConfidence { get; set; }
        public List<LabelCount> TopLabels { get; set; } = new();

        public string AccuracyText => Accuracy is null ? "אין עדיין משוב" : LabelFormatter.Percent(Accuracy.Value);
        public string AverageConfidenceText => LabelFormatter.Percent(AverageConfidence);
    }
}
