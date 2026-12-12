namespace Models
{
    public class ScanStats
    {
        public int TotalScans { get; set; }
        public int CorrectScans { get; set; }
        public int WrongScans { get; set; }
        public double AverageScore { get; set; }
        public string MostCommonLabel { get; set; } = string.Empty;

        public int NoFeedbackScans => TotalScans - CorrectScans - WrongScans;

        public double AccuracyPercentage
        {
            get
            {
                int withFeedback = CorrectScans + WrongScans;
                if (withFeedback == 0)
                    return 0;
                return Math.Round((double)CorrectScans / withFeedback * 100, 1);
            }
        }

        public string AverageScoreText => (AverageScore * 100).ToString("0.0") + "%";
    }
}
