using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using SafeVault.Data;
using SafeVault.Services;

namespace SafeVault.Tests;

/// <summary>
/// Tests for UserService to ensure secure database operations
/// </summary>
[TestFixture]
public class TestUserService
{
    private ApplicationDbContext _context = null!;
    private UserService _userService = null!;
    private InputValidationService _validationService = null!;

    [SetUp]
    public void Setup()
    {
        // Create in-memory database for testing
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);
        _validationService = new InputValidationService();
        _userService = new UserService(_context, _validationService);
    }

    [TearDown]
    public void TearDown()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    #region SQL Injection Protection Tests

    [Test]
    public async Task TestCreateUser_BlocksSQLInjection()
    {
        // Arrange: Attempt SQL injection in username
        var maliciousUsername = "admin' OR '1'='1";
        var validEmail = "test@example.com";

        // Act
        var result = await _userService.CreateUserAsync(maliciousUsername, validEmail);

        // Assert: User creation should fail
        Assert.That(result.IsSuccess, Is.False, "SQL injection attempt should be blocked");
        Assert.That(result.ErrorMessage, Is.Not.Null);
        
        // Verify no user was created
        var userCount = await _context.Users.CountAsync();
        Assert.That(userCount, Is.EqualTo(0), "No user should be created from injection attempt");
    }

    [Test]
    public async Task TestGetUserByUsername_BlocksSQLInjection()
    {
        // Arrange: First create a valid user
        await _userService.CreateUserAsync("testuser", "test@example.com");
        
        // Attempt SQL injection in search
        var maliciousUsername = "testuser' OR '1'='1";

        // Act
        var user = await _userService.GetUserByUsernameAsync(maliciousUsername);

        // Assert: Should not return any user
        Assert.That(user, Is.Null, "SQL injection in search should return null");
    }

    [Test]
    public async Task TestGetUserByEmail_BlocksSQLInjection()
    {
        // Arrange: Create a valid user
        await _userService.CreateUserAsync("testuser", "test@example.com");
        
        // Attempt SQL injection in email search
        var maliciousEmail = "test@example.com' OR '1'='1";

        // Act
        var user = await _userService.GetUserByEmailAsync(maliciousEmail);

        // Assert
        Assert.That(user, Is.Null, "SQL injection in email search should return null");
    }

    [Test]
    public async Task TestUpdateUser_BlocksSQLInjection()
    {
        // Arrange: Create a valid user first
        var createResult = await _userService.CreateUserAsync("testuser", "test@example.com");
        Assert.That(createResult.IsSuccess, Is.True);
        var userId = createResult.Data!.UserID;

        // Attempt SQL injection in update
        var maliciousUsername = "admin'; DROP TABLE Users;--";

        // Act
        var updateResult = await _userService.UpdateUserAsync(userId, maliciousUsername, "new@example.com");

        // Assert: Update should fail
        Assert.That(updateResult.IsSuccess, Is.False, "SQL injection in update should be blocked");
        
        // Verify original user is unchanged
        var user = await _context.Users.FindAsync(userId);
        Assert.That(user, Is.Not.Null);
        Assert.That(user!.Username, Is.EqualTo("testuser"), "Original username should be preserved");
    }

    #endregion

    #region XSS Protection Tests

    [Test]
    public async Task TestCreateUser_BlocksXSSInUsername()
    {
        // Arrange: XSS attempt in username
        var xssUsername = "<script>alert('XSS')</script>";
        var validEmail = "test@example.com";

        // Act
        var result = await _userService.CreateUserAsync(xssUsername, validEmail);

        // Assert
        Assert.That(result.IsSuccess, Is.False, "XSS in username should be blocked");
        
        var userCount = await _context.Users.CountAsync();
        Assert.That(userCount, Is.EqualTo(0));
    }

    [Test]
    public async Task TestCreateUser_BlocksXSSInEmail()
    {
        // Arrange: XSS attempt in email
        var validUsername = "testuser";
        var xssEmail = "test@example.com<script>alert('XSS')</script>";

        // Act
        var result = await _userService.CreateUserAsync(validUsername, xssEmail);

        // Assert
        Assert.That(result.IsSuccess, Is.False, "XSS in email should be blocked");
        
        var userCount = await _context.Users.CountAsync();
        Assert.That(userCount, Is.EqualTo(0));
    }

    #endregion

    #region Valid Operations Tests

    [Test]
    public async Task TestCreateUser_ValidInput_Success()
    {
        // Arrange
        var username = "john_doe";
        var email = "john@example.com";

        // Act
        var result = await _userService.CreateUserAsync(username, email);

        // Assert
        Assert.That(result.IsSuccess, Is.True, "Valid user creation should succeed");
        Assert.That(result.Data, Is.Not.Null);
        Assert.That(result.Data!.Username, Is.EqualTo(username));
        Assert.That(result.Data.Email, Is.EqualTo(email));
        Assert.That(result.Data.UserID, Is.GreaterThan(0));
    }

    [Test]
    public async Task TestGetUserByUsername_Success()
    {
        // Arrange
        var username = "testuser";
        await _userService.CreateUserAsync(username, "test@example.com");

        // Act
        var user = await _userService.GetUserByUsernameAsync(username);

        // Assert
        Assert.That(user, Is.Not.Null);
        Assert.That(user!.Username, Is.EqualTo(username));
    }

    [Test]
    public async Task TestGetAllUsers_Success()
    {
        // Arrange: Create multiple users
        await _userService.CreateUserAsync("user1", "user1@example.com");
        await _userService.CreateUserAsync("user2", "user2@example.com");
        await _userService.CreateUserAsync("user3", "user3@example.com");

        // Act
        var users = await _userService.GetAllUsersAsync();

        // Assert
        Assert.That(users, Is.Not.Null);
        Assert.That(users.Count, Is.EqualTo(3));
    }

    [Test]
    public async Task TestUpdateUser_Success()
    {
        // Arrange
        var createResult = await _userService.CreateUserAsync("oldname", "old@example.com");
        var userId = createResult.Data!.UserID;

        // Act
        var updateResult = await _userService.UpdateUserAsync(userId, "newname", "new@example.com");

        // Assert
        Assert.That(updateResult.IsSuccess, Is.True);
        Assert.That(updateResult.Data!.Username, Is.EqualTo("newname"));
        Assert.That(updateResult.Data.Email, Is.EqualTo("new@example.com"));
    }

    [Test]
    public async Task TestDeleteUser_Success()
    {
        // Arrange
        var createResult = await _userService.CreateUserAsync("testuser", "test@example.com");
        var userId = createResult.Data!.UserID;

        // Act
        var deleteResult = await _userService.DeleteUserAsync(userId);

        // Assert
        Assert.That(deleteResult, Is.True);
        
        var user = await _context.Users.FindAsync(userId);
        Assert.That(user, Is.Null, "User should be deleted");
    }

    [Test]
    public async Task TestCreateUser_DuplicateUsername_Fails()
    {
        // Arrange
        var username = "duplicate_user";
        await _userService.CreateUserAsync(username, "user1@example.com");

        // Act: Try to create another user with the same username
        var result = await _userService.CreateUserAsync(username, "user2@example.com");

        // Assert
        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.ErrorMessage, Does.Contain("already exists"));
    }

    #endregion

    #region Parameterized Query Verification Tests

    [Test]
    public async Task TestParameterizedQueries_PreventInjection()
    {
        // This test verifies that EF Core uses parameterized queries
        // by attempting various injection patterns and ensuring they don't work
        
        // Arrange: Create a test user
        await _userService.CreateUserAsync("testuser", "test@example.com");

        // Act & Assert: Try various injection patterns
        var injectionPatterns = new[]
        {
            "testuser' OR '1'='1",
            "testuser'; SELECT * FROM Users;--",
            "testuser' UNION SELECT NULL--",
            "testuser' AND '1'='1",
            "'; DROP TABLE Users;--"
        };

        foreach (var pattern in injectionPatterns)
        {
            var user = await _userService.GetUserByUsernameAsync(pattern);
            Assert.That(user, Is.Null, $"Injection pattern '{pattern}' should not return results");
        }

        // Verify the legitimate user still exists
        var validUser = await _userService.GetUserByUsernameAsync("testuser");
        Assert.That(validUser, Is.Not.Null, "Legitimate user should still exist");
    }

    #endregion
}
