using System.Text.RegularExpressions;
using System.Web;

namespace SafeVault.Services;

/// <summary>
/// Service to validate and sanitize user inputs to prevent XSS and injection attacks
/// </summary>
public class InputValidationService
{
    // Regex patterns for validation
    private static readonly Regex UsernameRegex = new(@"^[a-zA-Z0-9_]{3,50}$", RegexOptions.Compiled);
    private static readonly Regex EmailRegex = new(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$", RegexOptions.Compiled);
    
    // Dangerous characters and patterns that could indicate XSS or SQL injection
    private static readonly string[] DangerousPatterns = 
    {
        "<script", "</script>", "javascript:", "onerror=", "onload=",
        "onclick=", "eval(", "expression(", "vbscript:", "onmouseover=",
        "--", "';", "\";", "DROP", "DELETE", "INSERT", "UPDATE", "EXEC",
        "UNION", "SELECT"
    };

    /// <summary>
    /// Validates and sanitizes username input
    /// </summary>
    public ValidationResult ValidateUsername(string username)
    {
        if (string.IsNullOrWhiteSpace(username))
        {
            return new ValidationResult 
            { 
                IsValid = false, 
                ErrorMessage = "Username cannot be empty" 
            };
        }

        // Check for dangerous patterns
        if (ContainsDangerousPatterns(username))
        {
            return new ValidationResult 
            { 
                IsValid = false, 
                ErrorMessage = "Username contains invalid characters or patterns" 
            };
        }

        // Validate format
        if (!UsernameRegex.IsMatch(username))
        {
            return new ValidationResult 
            { 
                IsValid = false, 
                ErrorMessage = "Username must be 3-50 characters and contain only letters, numbers, and underscores" 
            };
        }

        return new ValidationResult 
        { 
            IsValid = true, 
            SanitizedValue = SanitizeInput(username) 
        };
    }

    /// <summary>
    /// Validates and sanitizes email input
    /// </summary>
    public ValidationResult ValidateEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return new ValidationResult 
            { 
                IsValid = false, 
                ErrorMessage = "Email cannot be empty" 
            };
        }

        // Check for dangerous patterns
        if (ContainsDangerousPatterns(email))
        {
            return new ValidationResult 
            { 
                IsValid = false, 
                ErrorMessage = "Email contains invalid characters or patterns" 
            };
        }

        // Validate format
        if (!EmailRegex.IsMatch(email))
        {
            return new ValidationResult 
            { 
                IsValid = false, 
                ErrorMessage = "Invalid email format" 
            };
        }

        return new ValidationResult 
        { 
            IsValid = true, 
            SanitizedValue = SanitizeInput(email) 
        };
    }

    /// <summary>
    /// Sanitizes input by encoding HTML and removing dangerous characters
    /// </summary>
    public string SanitizeInput(string input)
    {
        if (string.IsNullOrEmpty(input))
            return string.Empty;

        // HTML encode to prevent XSS
        var sanitized = HttpUtility.HtmlEncode(input);
        
        // Remove null bytes
        sanitized = sanitized.Replace("\0", string.Empty);
        
        return sanitized.Trim();
    }

    /// <summary>
    /// Checks if input contains dangerous patterns
    /// </summary>
    private bool ContainsDangerousPatterns(string input)
    {
        if (string.IsNullOrEmpty(input))
            return false;

        var lowerInput = input.ToLowerInvariant();
        
        foreach (var pattern in DangerousPatterns)
        {
            if (lowerInput.Contains(pattern.ToLowerInvariant()))
                return true;
        }

        return false;
    }
}

/// <summary>
/// Result of input validation
/// </summary>
public class ValidationResult
{
    public bool IsValid { get; set; }
    public string? ErrorMessage { get; set; }
    public string? SanitizedValue { get; set; }
}
