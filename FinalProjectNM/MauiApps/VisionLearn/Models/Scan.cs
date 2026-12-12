using SQLite;

namespace Models
{
    [Table("Scans")]
    public class Scan
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Indexed, NotNull]
        public int UserId { get; set; }

        [NotNull]
        public string ImagePath { get; set; } = string.Empty;

        [Indexed, NotNull]
        public string TopLabel { get; set; } = string.Empty;

        public double TopScore { get; set; }

        public bool? IsCorrect { get; set; }

        public string? CorrectLabel { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Ignore]
        public string ScoreText => (TopScore * 100).ToString("0.0") + "%";

        [Ignore]
        public string DateText => CreatedAt.ToString("dd/MM/yyyy HH:mm");

        [Ignore]
        public string FeedbackText
        {
            get
            {
                if (IsCorrect == true)
                    return "זוהה נכון ✓";
                if (IsCorrect == false)
                    return "זיהוי שגוי ✗";
                return "ללא משוב";
            }
        }
    }
}
