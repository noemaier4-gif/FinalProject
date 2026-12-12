namespace Models
{
    public class ScanFilterCriteria
    {
        public string SearchText { get; set; } = string.Empty;
        public bool OnlyWithoutFeedback { get; set; }
        public ScanSortOption SortBy { get; set; } = ScanSortOption.NewestFirst;
    }
}
