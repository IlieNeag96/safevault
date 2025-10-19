using Microsoft.EntityFrameworkCore;
using SafeVault.Data;
using SafeVault.Models;

namespace SafeVault.Services;

/// <summary>
/// Service for user authentication
/// </summary>
public class AuthenticationService
{
    private readonly ApplicationDbContext _context;
    private readonly PasswordHashingService _passwordService;
    private readonly InputValidationService _validationService;

    public AuthenticationService(
        ApplicationDbContext context,
        PasswordHashingService passwordService,
        InputValidationService validationService)
    {
        _context = context;
        _passwordService = passwordService;
        _validationService = validationService;
    }

    /// <summary>
    /// Registers a new user with hashed password
    /// </summary>
    public async Task<Result<User>> RegisterAsync(RegisterRequest request)
    {
        // Validate username
        var usernameValidation = _validationService.ValidateUsername(request.Username);
        if (!usernameValidation.IsValid)
        {
            return Result<User>.Failure(usernameValidation.ErrorMessage!);
        }

        // Validate email
        var emailValidation = _validationService.ValidateEmail(request.Email);
        if (!emailValidation.IsValid)
        {
            return Result<User>.Failure(emailValidation.ErrorMessage!);
        }

        // Validate password strength
        var passwordValidation = _passwordService.ValidatePasswordStrength(request.Password);
        if (!passwordValidation.IsValid)
        {
            return Result<User>.Failure(passwordValidation.ErrorMessage!);
        }

        // Check if username already exists
        var existingUser = await _context.Users
            .FirstOrDefaultAsync(u => u.Username == usernameValidation.SanitizedValue);

        if (existingUser != null)
        {
            return Result<User>.Failure("Username already exists");
        }

        // Check if email already exists
        var existingEmail = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == emailValidation.SanitizedValue);

        if (existingEmail != null)
        {
            return Result<User>.Failure("Email already exists");
        }

        // Hash password
        var passwordHash = _passwordService.HashPassword(request.Password);

        // Create user
        var user = new User
        {
            Username = usernameValidation.SanitizedValue!,
            Email = emailValidation.SanitizedValue!,
            PasswordHash = passwordHash,
            Role = request.Role,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        // Return a copy without password hash
        var userCopy = new User
        {
            UserID = user.UserID,
            Username = user.Username,
            Email = user.Email,
            Role = user.Role,
            CreatedAt = user.CreatedAt,
            LastLogin = user.LastLogin,
            IsActive = user.IsActive,
            PasswordHash = string.Empty
        };

        return Result<User>.Success(userCopy);
    }

    /// <summary>
    /// Authenticates a user by verifying username and password
    /// </summary>
    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        // Validate username format
        var usernameValidation = _validationService.ValidateUsername(request.Username);
        if (!usernameValidation.IsValid)
        {
            return new LoginResponse
            {
                Success = false,
                Message = "Invalid username or password"
            };
        }

        // Find user by username
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Username == usernameValidation.SanitizedValue);

        if (user == null)
        {
            // Don't reveal whether username exists
            return new LoginResponse
            {
                Success = false,
                Message = "Invalid username or password"
            };
        }

        // Check if user is active
        if (!user.IsActive)
        {
            return new LoginResponse
            {
                Success = false,
                Message = "Account is disabled"
            };
        }

        // Verify password
        if (!_passwordService.VerifyPassword(request.Password, user.PasswordHash))
        {
            return new LoginResponse
            {
                Success = false,
                Message = "Invalid username or password"
            };
        }

        // Update last login time
        user.LastLogin = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        // Create a copy without password hash
        var userCopy = new User
        {
            UserID = user.UserID,
            Username = user.Username,
            Email = user.Email,
            Role = user.Role,
            CreatedAt = user.CreatedAt,
            LastLogin = user.LastLogin,
            IsActive = user.IsActive,
            PasswordHash = string.Empty
        };

        return new LoginResponse
        {
            Success = true,
            Message = "Login successful",
            User = userCopy
        };
    }

    /// <summary>
    /// Gets a user by username
    /// </summary>
    public async Task<User?> GetUserByUsernameAsync(string username)
    {
        var validation = _validationService.ValidateUsername(username);
        if (!validation.IsValid)
        {
            return null;
        }

        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Username == validation.SanitizedValue);

        if (user != null)
        {
            user.PasswordHash = string.Empty; // Never expose password hash
        }

        return user;
    }

    /// <summary>
    /// Changes a user's password
    /// </summary>
    public async Task<Result<bool>> ChangePasswordAsync(string username, string oldPassword, string newPassword)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Username == username);

        if (user == null)
        {
            return Result<bool>.Failure("User not found");
        }

        // Verify old password
        if (!_passwordService.VerifyPassword(oldPassword, user.PasswordHash))
        {
            return Result<bool>.Failure("Current password is incorrect");
        }

        // Validate new password strength
        var passwordValidation = _passwordService.ValidatePasswordStrength(newPassword);
        if (!passwordValidation.IsValid)
        {
            return Result<bool>.Failure(passwordValidation.ErrorMessage!);
        }

        // Hash and update password
        user.PasswordHash = _passwordService.HashPassword(newPassword);
        await _context.SaveChangesAsync();

        return Result<bool>.Success(true);
    }
}
