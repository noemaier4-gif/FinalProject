using SQLite;

namespace Models
{
    [Table("Users")]
    public class User
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [NotNull]
        public string FullName { get; set; } = string.Empty;

        [Unique, NotNull]
        public string Username { get; set; } = string.Empty;

        [NotNull]
        public string Email { get; set; } = string.Empty;

        [NotNull]
        public string PasswordHash { get; set; } = string.Empty;

        [NotNull]
        public string Role { get; set; } = "User";

        public bool IsLocked { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Ignore]
        public bool IsAdmin => Role == "Admin";

        [Ignore]
        public string RoleText => IsAdmin ? "מנהל" : "משתמש רשום";

        [Ignore]
        public string StatusText => IsLocked ? "חסום" : "פעיל";
    }
}
