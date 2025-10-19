using NUnit.Framework;
using SafeVault.Models;
using SafeVault.Services;

namespace SafeVault.Tests;

/// <summary>
/// Tests for role-based authorization
/// </summary>
[TestFixture]
public class TestAuthorization
{
    private AuthorizationService _authService = null!;

    [SetUp]
    public void Setup()
    {
        _authService = new AuthorizationService();
    }

    #region Role Check Tests

    [Test]
    public void TestHasRole_AdminUser_ReturnsTrue()
    {
        // Arrange
        var adminUser = new User
        {
            UserID = 1,
            Username = "admin",
            Email = "admin@example.com",
            Role = UserRole.Admin,
            IsActive = true
        };

        // Act
        var result = _authService.HasRole(adminUser, UserRole.Admin);

        // Assert
        Assert.That(result, Is.True);
    }

    [Test]
    public void TestHasRole_RegularUser_ReturnsFalse()
    {
        // Arrange
        var regularUser = new User
        {
            UserID = 2,
            Username = "user",
            Email = "user@example.com",
            Role = UserRole.User,
            IsActive = true
        };

        // Act
        var result = _authService.HasRole(regularUser, UserRole.Admin);

        // Assert
        Assert.That(result, Is.False);
    }

    [Test]
    public void TestIsAdmin_AdminUser_ReturnsTrue()
    {
        // Arrange
        var adminUser = new User
        {
            UserID = 1,
            Username = "admin",
            Email = "admin@example.com",
            Role = UserRole.Admin,
            IsActive = true
        };

        // Act
        var result = _authService.IsAdmin(adminUser);

        // Assert
        Assert.That(result, Is.True);
    }

    [Test]
    public void TestIsAdmin_RegularUser_ReturnsFalse()
    {
        // Arrange
        var regularUser = new User
        {
            UserID = 2,
            Username = "user",
            Email = "user@example.com",
            Role = UserRole.User,
            IsActive = true
        };

        // Act
        var result = _authService.IsAdmin(regularUser);

        // Assert
        Assert.That(result, Is.False);
    }

    [Test]
    public void TestHasRole_NullUser_ReturnsFalse()
    {
        // Act
        var result = _authService.HasRole(null!, UserRole.Admin);

        // Assert
        Assert.That(result, Is.False);
    }

    #endregion

    #region Admin Authorization Tests

    [Test]
    public void TestAuthorizeAdmin_AdminUser_Success()
    {
        // Arrange
        var adminUser = new User
        {
            UserID = 1,
            Username = "admin",
            Email = "admin@example.com",
            Role = UserRole.Admin,
            IsActive = true
        };

        // Act
        var result = _authService.AuthorizeAdmin(adminUser);

        // Assert
        Assert.That(result.IsAuthorized, Is.True);
        Assert.That(result.Message, Is.EqualTo("Access granted"));
    }

    [Test]
    public void TestAuthorizeAdmin_RegularUser_Denied()
    {
        // Arrange
        var regularUser = new User
        {
            UserID = 2,
            Username = "user",
            Email = "user@example.com",
            Role = UserRole.User,
            IsActive = true
        };

        // Act
        var result = _authService.AuthorizeAdmin(regularUser);

        // Assert
        Assert.That(result.IsAuthorized, Is.False);
        Assert.That(result.Message, Does.Contain("Admin access required"));
    }

    [Test]
    public void TestAuthorizeAdmin_NullUser_Denied()
    {
        // Act
        var result = _authService.AuthorizeAdmin(null);

        // Assert
        Assert.That(result.IsAuthorized, Is.False);
        Assert.That(result.Message, Does.Contain("not authenticated"));
    }

    [Test]
    public void TestAuthorizeAdmin_InactiveAdmin_Denied()
    {
        // Arrange
        var inactiveAdmin = new User
        {
            UserID = 1,
            Username = "admin",
            Email = "admin@example.com",
            Role = UserRole.Admin,
            IsActive = false // Deactivated account
        };

        // Act
        var result = _authService.AuthorizeAdmin(inactiveAdmin);

        // Assert
        Assert.That(result.IsAuthorized, Is.False);
        Assert.That(result.Message, Does.Contain("disabled"));
    }

    #endregion

    #region User Or Admin Authorization Tests

    [Test]
    public void TestAuthorizeUserOrAdmin_UserAccessingOwnData_Granted()
    {
        // Arrange
        var user = new User
        {
            UserID = 5,
            Username = "user",
            Email = "user@example.com",
            Role = UserRole.User,
            IsActive = true
        };

        // Act
        var result = _authService.AuthorizeUserOrAdmin(user, 5); // Same user ID

        // Assert
        Assert.That(result.IsAuthorized, Is.True);
    }

    [Test]
    public void TestAuthorizeUserOrAdmin_UserAccessingOthersData_Denied()
    {
        // Arrange
        var user = new User
        {
            UserID = 5,
            Username = "user",
            Email = "user@example.com",
            Role = UserRole.User,
            IsActive = true
        };

        // Act
        var result = _authService.AuthorizeUserOrAdmin(user, 10); // Different user ID

        // Assert
        Assert.That(result.IsAuthorized, Is.False);
        Assert.That(result.Message, Does.Contain("denied"));
    }

    [Test]
    public void TestAuthorizeUserOrAdmin_AdminAccessingAnyData_Granted()
    {
        // Arrange
        var admin = new User
        {
            UserID = 1,
            Username = "admin",
            Email = "admin@example.com",
            Role = UserRole.Admin,
            IsActive = true
        };

        // Act
        var result = _authService.AuthorizeUserOrAdmin(admin, 100); // Any user ID

        // Assert
        Assert.That(result.IsAuthorized, Is.True);
    }

    [Test]
    public void TestAuthorizeUserOrAdmin_NullUser_Denied()
    {
        // Act
        var result = _authService.AuthorizeUserOrAdmin(null, 5);

        // Assert
        Assert.That(result.IsAuthorized, Is.False);
        Assert.That(result.Message, Does.Contain("not authenticated"));
    }

    [Test]
    public void TestAuthorizeUserOrAdmin_InactiveUser_Denied()
    {
        // Arrange
        var inactiveUser = new User
        {
            UserID = 5,
            Username = "user",
            Email = "user@example.com",
            Role = UserRole.User,
            IsActive = false
        };

        // Act
        var result = _authService.AuthorizeUserOrAdmin(inactiveUser, 5);

        // Assert
        Assert.That(result.IsAuthorized, Is.False);
        Assert.That(result.Message, Does.Contain("disabled"));
    }

    #endregion

    #region Action-Based Authorization Tests

    [Test]
    public void TestCanPerformAction_ViewUsers_AllUsersAllowed()
    {
        // Arrange
        var regularUser = new User
        {
            UserID = 2,
            Username = "user",
            Email = "user@example.com",
            Role = UserRole.User,
            IsActive = true
        };

        // Act
        var result = _authService.CanPerformAction(regularUser, "view_users");

        // Assert
        Assert.That(result, Is.True);
    }

    [Test]
    public void TestCanPerformAction_CreateUser_OnlyAdminAllowed()
    {
        // Arrange
        var regularUser = new User
        {
            UserID = 2,
            Username = "user",
            Email = "user@example.com",
            Role = UserRole.User,
            IsActive = true
        };

        var adminUser = new User
        {
            UserID = 1,
            Username = "admin",
            Email = "admin@example.com",
            Role = UserRole.Admin,
            IsActive = true
        };

        // Act
        var regularResult = _authService.CanPerformAction(regularUser, "create_user");
        var adminResult = _authService.CanPerformAction(adminUser, "create_user");

        // Assert
        Assert.That(regularResult, Is.False);
        Assert.That(adminResult, Is.True);
    }

    [Test]
    public void TestCanPerformAction_DeleteUser_OnlyAdminAllowed()
    {
        // Arrange
        var regularUser = new User
        {
            UserID = 2,
            Username = "user",
            Email = "user@example.com",
            Role = UserRole.User,
            IsActive = true
        };

        var adminUser = new User
        {
            UserID = 1,
            Username = "admin",
            Email = "admin@example.com",
            Role = UserRole.Admin,
            IsActive = true
        };

        // Act
        var regularResult = _authService.CanPerformAction(regularUser, "delete_user");
        var adminResult = _authService.CanPerformAction(adminUser, "delete_user");

        // Assert
        Assert.That(regularResult, Is.False);
        Assert.That(adminResult, Is.True);
    }

    [Test]
    public void TestCanPerformAction_EditRoles_OnlyAdminAllowed()
    {
        // Arrange
        var regularUser = new User
        {
            UserID = 2,
            Username = "user",
            Email = "user@example.com",
            Role = UserRole.User,
            IsActive = true
        };

        var adminUser = new User
        {
            UserID = 1,
            Username = "admin",
            Email = "admin@example.com",
            Role = UserRole.Admin,
            IsActive = true
        };

        // Act
        var regularResult = _authService.CanPerformAction(regularUser, "edit_roles");
        var adminResult = _authService.CanPerformAction(adminUser, "edit_roles");

        // Assert
        Assert.That(regularResult, Is.False);
        Assert.That(adminResult, Is.True);
    }

    [Test]
    public void TestCanPerformAction_AdminDashboard_OnlyAdminAllowed()
    {
        // Arrange
        var regularUser = new User
        {
            UserID = 2,
            Username = "user",
            Email = "user@example.com",
            Role = UserRole.User,
            IsActive = true
        };

        var adminUser = new User
        {
            UserID = 1,
            Username = "admin",
            Email = "admin@example.com",
            Role = UserRole.Admin,
            IsActive = true
        };

        // Act
        var regularResult = _authService.CanPerformAction(regularUser, "admin_dashboard");
        var adminResult = _authService.CanPerformAction(adminUser, "admin_dashboard");

        // Assert
        Assert.That(regularResult, Is.False);
        Assert.That(adminResult, Is.True);
    }

    [Test]
    public void TestCanPerformAction_ViewDashboard_AllUsersAllowed()
    {
        // Arrange
        var regularUser = new User
        {
            UserID = 2,
            Username = "user",
            Email = "user@example.com",
            Role = UserRole.User,
            IsActive = true
        };

        // Act
        var result = _authService.CanPerformAction(regularUser, "view_dashboard");

        // Assert
        Assert.That(result, Is.True);
    }

    [Test]
    public void TestCanPerformAction_UnknownAction_Denied()
    {
        // Arrange
        var adminUser = new User
        {
            UserID = 1,
            Username = "admin",
            Email = "admin@example.com",
            Role = UserRole.Admin,
            IsActive = true
        };

        // Act
        var result = _authService.CanPerformAction(adminUser, "unknown_action");

        // Assert
        Assert.That(result, Is.False);
    }

    [Test]
    public void TestCanPerformAction_NullUser_Denied()
    {
        // Act
        var result = _authService.CanPerformAction(null!, "view_users");

        // Assert
        Assert.That(result, Is.False);
    }

    [Test]
    public void TestCanPerformAction_InactiveUser_Denied()
    {
        // Arrange
        var inactiveUser = new User
        {
            UserID = 2,
            Username = "user",
            Email = "user@example.com",
            Role = UserRole.User,
            IsActive = false
        };

        // Act
        var result = _authService.CanPerformAction(inactiveUser, "view_users");

        // Assert
        Assert.That(result, Is.False);
    }

    #endregion

    #region Security Tests

    [Test]
    public void TestAuthorization_UnauthorizedAccessAttempts_AllDenied()
    {
        // Arrange: Regular user trying various admin actions
        var regularUser = new User
        {
            UserID = 2,
            Username = "user",
            Email = "user@example.com",
            Role = UserRole.User,
            IsActive = true
        };

        var adminActions = new[]
        {
            "create_user",
            "delete_user",
            "edit_roles",
            "admin_dashboard"
        };

        // Act & Assert
        foreach (var action in adminActions)
        {
            var result = _authService.CanPerformAction(regularUser, action);
            Assert.That(result, Is.False, $"Regular user should not be able to perform {action}");
        }
    }

    [Test]
    public void TestAuthorization_AdminCanPerformAllActions()
    {
        // Arrange
        var adminUser = new User
        {
            UserID = 1,
            Username = "admin",
            Email = "admin@example.com",
            Role = UserRole.Admin,
            IsActive = true
        };

        var allActions = new[]
        {
            "view_users",
            "create_user",
            "delete_user",
            "edit_roles",
            "view_dashboard",
            "admin_dashboard"
        };

        // Act & Assert
        foreach (var action in allActions)
        {
            var result = _authService.CanPerformAction(adminUser, action);
            Assert.That(result, Is.True, $"Admin should be able to perform {action}");
        }
    }

    #endregion
}
