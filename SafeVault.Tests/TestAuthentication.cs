using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using SafeVault.Data;
using SafeVault.Models;
using SafeVault.Services;

namespace SafeVault.Tests;

/// <summary>
/// Tests for authentication service - user registration and login
/// </summary>
[TestFixture]
public class TestAuthentication
{
    private ApplicationDbContext _context = null!;
    private AuthenticationService _authService = null!;
    private PasswordHashingService _passwordService = null!;
    private InputValidationService _validationService = null!;

    [SetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);
        _passwordService = new PasswordHashingService();
        _validationService = new InputValidationService();
        _authService = new AuthenticationService(_context, _passwordService, _validationService);
    }

    [TearDown]
    public void TearDown()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    #region Registration Tests

    [Test]
    public async Task TestRegister_ValidUser_Success()
    {
        // Arrange
        var request = new RegisterRequest
        {
            Username = "testuser",
            Email = "test@example.com",
            Password = "SecurePass123!",
            Role = UserRole.User
        };

        // Act
        var result = await _authService.RegisterAsync(request);

        // Assert
        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Data, Is.Not.Null);
        Assert.That(result.Data!.Username, Is.EqualTo("testuser"));
        Assert.That(result.Data.Email, Is.EqualTo("test@example.com"));
        Assert.That(result.Data.Role, Is.EqualTo(UserRole.User));
        Assert.That(result.Data.PasswordHash, Is.Empty); // Should not return hash
    }

    [Test]
    public async Task TestRegister_AdminRole_Success()
    {
        // Arrange
        var request = new RegisterRequest
        {
            Username = "admin_user",
            Email = "admin@example.com",
            Password = "AdminPass123!",
            Role = UserRole.Admin
        };

        // Act
        var result = await _authService.RegisterAsync(request);

        // Assert
        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Data!.Role, Is.EqualTo(UserRole.Admin));
    }

    [Test]
    public async Task TestRegister_WeakPassword_Fails()
    {
        // Arrange
        var request = new RegisterRequest
        {
            Username = "testuser",
            Email = "test@example.com",
            Password = "weak", // Too short, no uppercase, no special char
            Role = UserRole.User
        };

        // Act
        var result = await _authService.RegisterAsync(request);

        // Assert
        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.ErrorMessage, Is.Not.Null);
    }

    [Test]
    public async Task TestRegister_DuplicateUsername_Fails()
    {
        // Arrange
        var request1 = new RegisterRequest
        {
            Username = "testuser",
            Email = "test1@example.com",
            Password = "SecurePass123!",
            Role = UserRole.User
        };

        var request2 = new RegisterRequest
        {
            Username = "testuser", // Same username
            Email = "test2@example.com",
            Password = "SecurePass456!",
            Role = UserRole.User
        };

        // Act
        await _authService.RegisterAsync(request1);
        var result = await _authService.RegisterAsync(request2);

        // Assert
        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.ErrorMessage, Does.Contain("already exists"));
    }

    [Test]
    public async Task TestRegister_DuplicateEmail_Fails()
    {
        // Arrange
        var request1 = new RegisterRequest
        {
            Username = "user1",
            Email = "test@example.com",
            Password = "SecurePass123!",
            Role = UserRole.User
        };

        var request2 = new RegisterRequest
        {
            Username = "user2",
            Email = "test@example.com", // Same email
            Password = "SecurePass456!",
            Role = UserRole.User
        };

        // Act
        await _authService.RegisterAsync(request1);
        var result = await _authService.RegisterAsync(request2);

        // Assert
        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.ErrorMessage, Does.Contain("already exists"));
    }

    [Test]
    public async Task TestRegister_InvalidUsername_Fails()
    {
        // Arrange
        var request = new RegisterRequest
        {
            Username = "<script>alert('xss')</script>",
            Email = "test@example.com",
            Password = "SecurePass123!",
            Role = UserRole.User
        };

        // Act
        var result = await _authService.RegisterAsync(request);

        // Assert
        Assert.That(result.IsSuccess, Is.False);
    }

    #endregion

    #region Login Tests

    [Test]
    public async Task TestLogin_ValidCredentials_Success()
    {
        // Arrange: Register a user first
        var registerRequest = new RegisterRequest
        {
            Username = "testuser",
            Email = "test@example.com",
            Password = "SecurePass123!",
            Role = UserRole.User
        };
        await _authService.RegisterAsync(registerRequest);

        var loginRequest = new LoginRequest
        {
            Username = "testuser",
            Password = "SecurePass123!"
        };

        // Act
        var result = await _authService.LoginAsync(loginRequest);

        // Assert
        Assert.That(result.Success, Is.True);
        Assert.That(result.User, Is.Not.Null);
        Assert.That(result.User!.Username, Is.EqualTo("testuser"));
        Assert.That(result.Message, Is.EqualTo("Login successful"));
    }

    [Test]
    public async Task TestLogin_InvalidPassword_Fails()
    {
        // Arrange: Register a user
        var registerRequest = new RegisterRequest
        {
            Username = "testuser",
            Email = "test@example.com",
            Password = "SecurePass123!",
            Role = UserRole.User
        };
        await _authService.RegisterAsync(registerRequest);

        var loginRequest = new LoginRequest
        {
            Username = "testuser",
            Password = "WrongPassword123!"
        };

        // Act
        var result = await _authService.LoginAsync(loginRequest);

        // Assert
        Assert.That(result.Success, Is.False);
        Assert.That(result.Message, Does.Contain("Invalid"));
        Assert.That(result.User, Is.Null);
    }

    [Test]
    public async Task TestLogin_NonexistentUser_Fails()
    {
        // Arrange
        var loginRequest = new LoginRequest
        {
            Username = "nonexistent",
            Password = "SecurePass123!"
        };

        // Act
        var result = await _authService.LoginAsync(loginRequest);

        // Assert
        Assert.That(result.Success, Is.False);
        Assert.That(result.Message, Does.Contain("Invalid"));
    }

    [Test]
    public async Task TestLogin_SQLInjectionAttempt_Fails()
    {
        // Arrange: Try SQL injection in username
        var loginRequest = new LoginRequest
        {
            Username = "admin' OR '1'='1",
            Password = "anything"
        };

        // Act
        var result = await _authService.LoginAsync(loginRequest);

        // Assert
        Assert.That(result.Success, Is.False);
    }

    [Test]
    public async Task TestLogin_UpdatesLastLogin()
    {
        // Arrange
        var registerRequest = new RegisterRequest
        {
            Username = "testuser",
            Email = "test@example.com",
            Password = "SecurePass123!",
            Role = UserRole.User
        };
        await _authService.RegisterAsync(registerRequest);

        var loginRequest = new LoginRequest
        {
            Username = "testuser",
            Password = "SecurePass123!"
        };

        // Act
        var beforeLogin = DateTime.UtcNow;
        await Task.Delay(10); // Small delay
        var result = await _authService.LoginAsync(loginRequest);

        // Assert
        Assert.That(result.Success, Is.True);
        Assert.That(result.User!.LastLogin, Is.Not.Null);
        Assert.That(result.User.LastLogin!.Value, Is.GreaterThanOrEqualTo(beforeLogin));
    }

    [Test]
    public async Task TestLogin_InactiveUser_Fails()
    {
        // Arrange: Register and then deactivate user
        var registerRequest = new RegisterRequest
        {
            Username = "testuser",
            Email = "test@example.com",
            Password = "SecurePass123!",
            Role = UserRole.User
        };
        await _authService.RegisterAsync(registerRequest);

        // Deactivate user directly in database
        var user = await _context.Users.FirstAsync(u => u.Username == "testuser");
        user.IsActive = false;
        await _context.SaveChangesAsync();

        var loginRequest = new LoginRequest
        {
            Username = "testuser",
            Password = "SecurePass123!"
        };

        // Act
        var result = await _authService.LoginAsync(loginRequest);

        // Assert
        Assert.That(result.Success, Is.False);
        Assert.That(result.Message, Does.Contain("disabled"));
    }

    #endregion

    #region Password Change Tests

    [Test]
    public async Task TestChangePassword_ValidOldPassword_Success()
    {
        // Arrange: Register user
        var registerRequest = new RegisterRequest
        {
            Username = "testuser",
            Email = "test@example.com",
            Password = "OldPass123!",
            Role = UserRole.User
        };
        await _authService.RegisterAsync(registerRequest);

        // Act: Change password
        var result = await _authService.ChangePasswordAsync("testuser", "OldPass123!", "NewPass456!");

        // Assert
        Assert.That(result.IsSuccess, Is.True);

        // Verify new password works
        var loginResult = await _authService.LoginAsync(new LoginRequest
        {
            Username = "testuser",
            Password = "NewPass456!"
        });
        Assert.That(loginResult.Success, Is.True);
    }

    [Test]
    public async Task TestChangePassword_IncorrectOldPassword_Fails()
    {
        // Arrange
        var registerRequest = new RegisterRequest
        {
            Username = "testuser",
            Email = "test@example.com",
            Password = "OldPass123!",
            Role = UserRole.User
        };
        await _authService.RegisterAsync(registerRequest);

        // Act
        var result = await _authService.ChangePasswordAsync("testuser", "WrongOldPass!", "NewPass456!");

        // Assert
        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.ErrorMessage, Does.Contain("incorrect"));
    }

    [Test]
    public async Task TestChangePassword_WeakNewPassword_Fails()
    {
        // Arrange
        var registerRequest = new RegisterRequest
        {
            Username = "testuser",
            Email = "test@example.com",
            Password = "OldPass123!",
            Role = UserRole.User
        };
        await _authService.RegisterAsync(registerRequest);

        // Act
        var result = await _authService.ChangePasswordAsync("testuser", "OldPass123!", "weak");

        // Assert
        Assert.That(result.IsSuccess, Is.False);
    }

    #endregion

    #region Security Tests

    [Test]
    public async Task TestAuthentication_DoesNotExposePasswordHash()
    {
        // Arrange & Act
        var registerRequest = new RegisterRequest
        {
            Username = "testuser",
            Email = "test@example.com",
            Password = "SecurePass123!",
            Role = UserRole.User
        };
        var registerResult = await _authService.RegisterAsync(registerRequest);
        
        var loginResult = await _authService.LoginAsync(new LoginRequest
        {
            Username = "testuser",
            Password = "SecurePass123!"
        });

        var userByUsername = await _authService.GetUserByUsernameAsync("testuser");

        // Assert: None of these should return password hash
        Assert.That(registerResult.Data, Is.Not.Null);
        Assert.That(registerResult.Data!.PasswordHash, Is.Empty);
        Assert.That(loginResult.User, Is.Not.Null);
        Assert.That(loginResult.User!.PasswordHash, Is.Empty);
        Assert.That(userByUsername, Is.Not.Null);
        Assert.That(userByUsername!.PasswordHash, Is.Empty);
    }

    [Test]
    public async Task TestAuthentication_PasswordsAreHashed()
    {
        // Arrange & Act
        var registerRequest = new RegisterRequest
        {
            Username = "testuser",
            Email = "test@example.com",
            Password = "SecurePass123!",
            Role = UserRole.User
        };
        await _authService.RegisterAsync(registerRequest);

        // Check database directly (AsNoTracking to get fresh copy)
        var user = await _context.Users.AsNoTracking().FirstAsync(u => u.Username == "testuser");

        // Assert: Password in database should be hashed (BCrypt format)
        Assert.That(user.PasswordHash, Is.Not.EqualTo("SecurePass123!"));
        Assert.That(user.PasswordHash, Does.StartWith("$2"));
        Assert.That(user.PasswordHash.Length, Is.GreaterThan(50));
    }

    #endregion
}
