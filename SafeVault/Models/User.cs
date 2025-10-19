namespace SafeVault.Models;

/// <summary>
/// Represents a user in the SafeVault application
/// </summary>
public class User
{
    public int UserID { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}
