namespace Models
{
    public class ScanSummary : ObservableModel
    {
        private string? _localImagePath;

        public int Id { get; set; }
        public string TopLabel { get; set; } = string.Empty;
        public double TopConfidence { get; set; }
        public bool? IsCorrect { get; set; }
        public DateTime CreatedAt { get; set; }

        public string? LocalImagePath
        {
            get => _localImagePath;
            set => SetProperty(ref _localImagePath, value);
        }

        public string DisplayLabel => LabelFormatter.Pretty(TopLabel);
        public string ConfidenceText => LabelFormatter.Percent(TopConfidence);
        public string DateText => CreatedAt.ToLocalTime().ToString("dd/MM/yyyy HH:mm");
    }
}
