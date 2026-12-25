namespace TaskApi.Models;

public record TodoRequest(string? Title, bool IsCompleted = false);
