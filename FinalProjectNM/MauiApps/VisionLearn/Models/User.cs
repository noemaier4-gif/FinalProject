namespace Models
{
    public class User
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public string Username { get; set; } = "";
        public string Email { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public string Role { get; set; } = "User";
        public bool IsLocked { get; set; }
        public string CreatedAt { get; set; } = "";

        public bool IsAdmin => Role == "Admin";

        public string RoleText => IsAdmin ? "מנהל" : "משתמש רשום";

        public string StatusText => IsLocked ? "חסום" : "פעיל";
    }
}
