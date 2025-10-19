using Microsoft.EntityFrameworkCore;
using SafeVault.Data;
using SafeVault.Models;

namespace SafeVault.Services;

/// <summary>
/// Service for secure user data operations using parameterized queries
/// </summary>
public class UserService
{
    private readonly ApplicationDbContext _context;
    private readonly InputValidationService _validationService;

    public UserService(ApplicationDbContext context, InputValidationService validationService)
    {
        _context = context;
        _validationService = validationService;
    }

    /// <summary>
    /// Creates a new user with validated inputs (prevents SQL injection via parameterized queries)
    /// Note: This method is for creating users WITHOUT authentication. For user registration with passwords, use AuthenticationService.
    /// </summary>
    public async Task<Result<User>> CreateUserAsync(string username, string email)
    {
        // Validate inputs
        var usernameValidation = _validationService.ValidateUsername(username);
        if (!usernameValidation.IsValid)
        {
            return Result<User>.Failure(usernameValidation.ErrorMessage!);
        }

        var emailValidation = _validationService.ValidateEmail(email);
        if (!emailValidation.IsValid)
        {
            return Result<User>.Failure(emailValidation.ErrorMessage!);
        }

        // Check if user already exists (using parameterized query via EF Core)
        var existingUser = await _context.Users
            .FirstOrDefaultAsync(u => u.Username == usernameValidation.SanitizedValue);

        if (existingUser != null)
        {
            return Result<User>.Failure("Username already exists");
        }

        // Create new user (EF Core uses parameterized queries automatically)
        var user = new User
        {
            Username = usernameValidation.SanitizedValue!,
            Email = emailValidation.SanitizedValue!,
            PasswordHash = string.Empty, // No password for simple user creation
            Role = UserRole.User,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return Result<User>.Success(user);
    }

    /// <summary>
    /// Retrieves a user by username (using parameterized query to prevent SQL injection)
    /// </summary>
    public async Task<User?> GetUserByUsernameAsync(string username)
    {
        // Validate input
        var validation = _validationService.ValidateUsername(username);
        if (!validation.IsValid)
        {
            return null;
        }

        // EF Core automatically uses parameterized queries
        // This is safe from SQL injection
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Username == validation.SanitizedValue);

        if (user != null)
        {
            user.PasswordHash = string.Empty; // Never expose password hash
        }

        return user;
    }

    /// <summary>
    /// Retrieves a user by email (using parameterized query to prevent SQL injection)
    /// </summary>
    public async Task<User?> GetUserByEmailAsync(string email)
    {
        // Validate input
        var validation = _validationService.ValidateEmail(email);
        if (!validation.IsValid)
        {
            return null;
        }

        // EF Core automatically uses parameterized queries
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == validation.SanitizedValue);

        if (user != null)
        {
            user.PasswordHash = string.Empty; // Never expose password hash
        }

        return user;
    }

    /// <summary>
    /// Gets all users (safely)
    /// </summary>
    public async Task<List<User>> GetAllUsersAsync()
    {
        var users = await _context.Users.ToListAsync();
        
        // Don't expose password hashes
        foreach (var user in users)
        {
            user.PasswordHash = string.Empty;
        }
        
        return users;
    }

    /// <summary>
    /// Updates a user (using parameterized queries)
    /// </summary>
    public async Task<Result<User>> UpdateUserAsync(int userId, string username, string email)
    {
        // Validate inputs
        var usernameValidation = _validationService.ValidateUsername(username);
        if (!usernameValidation.IsValid)
        {
            return Result<User>.Failure(usernameValidation.ErrorMessage!);
        }

        var emailValidation = _validationService.ValidateEmail(email);
        if (!emailValidation.IsValid)
        {
            return Result<User>.Failure(emailValidation.ErrorMessage!);
        }

        var user = await _context.Users.FindAsync(userId);
        if (user == null)
        {
            return Result<User>.Failure("User not found");
        }

        user.Username = usernameValidation.SanitizedValue!;
        user.Email = emailValidation.SanitizedValue!;

        await _context.SaveChangesAsync();

        // Don't return password hash
        user.PasswordHash = string.Empty;
        return Result<User>.Success(user);
    }

    /// <summary>
    /// Deletes a user by ID
    /// </summary>
    public async Task<bool> DeleteUserAsync(int userId)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user == null)
        {
            return false;
        }

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
        return true;
    }
}

/// <summary>
/// Generic result wrapper for service operations
/// </summary>
public class Result<T>
{
    public bool IsSuccess { get; set; }
    public T? Data { get; set; }
    public string? ErrorMessage { get; set; }

    public static Result<T> Success(T data) => new() { IsSuccess = true, Data = data };
    public static Result<T> Failure(string error) => new() { IsSuccess = false, ErrorMessage = error };
}
