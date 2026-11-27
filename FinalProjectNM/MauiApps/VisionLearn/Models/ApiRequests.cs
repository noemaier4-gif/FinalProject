namespace Models
{
    public record LoginRequest(string Username, string Password);

    public record RegisterRequest(string Username, string Password);

    public record FeedbackRequest(bool IsCorrect, string? CorrectedLabel);

    public record ApiError(string? Message);
}
