namespace VisionLearn.Server.Models;

public class ScanPrediction
{
    public int Id { get; set; }
    public int ScanId { get; set; }
    public Scan? Scan { get; set; }

    public int Rank { get; set; }
    public int ClassIndex { get; set; }
    public string Label { get; set; } = string.Empty;
    public double Confidence { get; set; }
}
