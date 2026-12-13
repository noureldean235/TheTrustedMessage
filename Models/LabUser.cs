namespace TheTrustedMessage.Models;

public sealed record LabUser(
    int Id,
    string Username,
    string Email,
    string Password,
    string Role);
