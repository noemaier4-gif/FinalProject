namespace Models
{
    public class ContactMessage
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public string Subject { get; set; } = "";
        public string Message { get; set; } = "";
        public bool IsHandled { get; set; }
        public string CreatedAt { get; set; } = "";

        public string StatusText => IsHandled ? "טופלה" : "חדשה";
    }
}
