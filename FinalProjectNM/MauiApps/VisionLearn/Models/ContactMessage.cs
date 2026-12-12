using SQLite;

namespace Models
{
    [Table("ContactMessages")]
    public class ContactMessage
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [NotNull]
        public string Name { get; set; } = string.Empty;

        [NotNull]
        public string Email { get; set; } = string.Empty;

        [NotNull]
        public string Subject { get; set; } = string.Empty;

        [NotNull]
        public string Message { get; set; } = string.Empty;

        [Indexed]
        public bool IsHandled { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Ignore]
        public string StatusText => IsHandled ? "טופלה" : "חדשה";

        [Ignore]
        public string DateText => CreatedAt.ToString("dd/MM/yyyy HH:mm");
    }
}
