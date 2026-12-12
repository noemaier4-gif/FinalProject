using SQLite;

namespace Models
{
    [Table("Predictions")]
    public class Prediction
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Indexed, NotNull]
        public int ScanId { get; set; }

        public int Rank { get; set; }

        [NotNull]
        public string Label { get; set; } = string.Empty;

        public double Score { get; set; }

        [Ignore]
        public string ScoreText => (Score * 100).ToString("0.0") + "%";
    }
}
