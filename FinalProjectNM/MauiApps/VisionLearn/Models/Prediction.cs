namespace Models
{
    public class Prediction
    {
        public int Rank { get; set; }
        public string Label { get; set; } = string.Empty;
        public double Confidence { get; set; }

        public string DisplayLabel => LabelFormatter.Pretty(Label);
        public string ConfidenceText => LabelFormatter.Percent(Confidence);
    }
}
