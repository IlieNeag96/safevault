using BCrypt.Net;

namespace SafeVault.Services;

/// <summary>
/// Service for secure password hashing and verification using BCrypt
/// </summary>
public class PasswordHashingService
{
    // BCrypt work factor (cost) - higher = more secure but slower
    // 12 is a good balance for 2025
    private const int WorkFactor = 12;

    /// <summary>
    /// Hashes a password using BCrypt with salt
    /// </summary>
    /// <param name="password">Plain text password</param>
    /// <returns>Hashed password</returns>
    public string HashPassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
        {
            throw new ArgumentException("Password cannot be empty", nameof(password));
        }

        // BCrypt automatically generates a salt and includes it in the hash
        return BCrypt.Net.BCrypt.HashPassword(password, WorkFactor);
    }

    /// <summary>
    /// Verifies a password against a hash
    /// </summary>
    /// <param name="password">Plain text password to verify</param>
    /// <param name="hash">Previously hashed password</param>
    /// <returns>True if password matches, false otherwise</returns>
    public bool VerifyPassword(string password, string hash)
    {
        if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(hash))
        {
            return false;
        }

        try
        {
            return BCrypt.Net.BCrypt.Verify(password, hash);
        }
        catch
        {
            // Invalid hash format or other BCrypt error
            return false;
        }
    }

    /// <summary>
    /// Validates password strength
    /// </summary>
    /// <param name="password">Password to validate</param>
    /// <returns>Validation result with any error messages</returns>
    public PasswordStrengthResult ValidatePasswordStrength(string password)
    {
        var result = new PasswordStrengthResult { IsValid = true };

        if (string.IsNullOrWhiteSpace(password))
        {
            result.IsValid = false;
            result.ErrorMessage = "Password cannot be empty";
            return result;
        }

        if (password.Length < 8)
        {
            result.IsValid = false;
            result.ErrorMessage = "Password must be at least 8 characters long";
            return result;
        }

        if (password.Length > 100)
        {
            result.IsValid = false;
            result.ErrorMessage = "Password cannot exceed 100 characters";
            return result;
        }

        // Check for at least one uppercase letter
        if (!password.Any(char.IsUpper))
        {
            result.IsValid = false;
            result.ErrorMessage = "Password must contain at least one uppercase letter";
            return result;
        }

        // Check for at least one lowercase letter
        if (!password.Any(char.IsLower))
        {
            result.IsValid = false;
            result.ErrorMessage = "Password must contain at least one lowercase letter";
            return result;
        }

        // Check for at least one digit
        if (!password.Any(char.IsDigit))
        {
            result.IsValid = false;
            result.ErrorMessage = "Password must contain at least one digit";
            return result;
        }

        // Check for at least one special character
        if (!password.Any(ch => !char.IsLetterOrDigit(ch)))
        {
            result.IsValid = false;
            result.ErrorMessage = "Password must contain at least one special character";
            return result;
        }

        return result;
    }
}

/// <summary>
/// Result of password strength validation
/// </summary>
public class PasswordStrengthResult
{
    public bool IsValid { get; set; }
    public string? ErrorMessage { get; set; }
}
