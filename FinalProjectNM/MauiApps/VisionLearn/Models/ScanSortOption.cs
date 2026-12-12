namespace Models
{
    public enum ScanSortOption
    {
        NewestFirst,
        OldestFirst,
        HighestScore,
        Alphabetical
    }

    public class ScanSortOptionItem
    {
        public ScanSortOption Option { get; set; }
        public string DisplayName { get; set; } = string.Empty;

        public static List<ScanSortOptionItem> AllOptions => new List<ScanSortOptionItem>
        {
            new ScanSortOptionItem { Option = ScanSortOption.NewestFirst, DisplayName = "החדשים ביותר" },
            new ScanSortOptionItem { Option = ScanSortOption.OldestFirst, DisplayName = "הישנים ביותר" },
            new ScanSortOptionItem { Option = ScanSortOption.HighestScore, DisplayName = "הביטחון הגבוה ביותר" },
            new ScanSortOptionItem { Option = ScanSortOption.Alphabetical, DisplayName = "לפי שם (א-ב)" }
        };
    }
}
