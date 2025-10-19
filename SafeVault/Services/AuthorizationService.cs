using SafeVault.Models;

namespace SafeVault.Services;

/// <summary>
/// Service for role-based authorization
/// </summary>
public class AuthorizationService
{
    /// <summary>
    /// Checks if a user has a specific role
    /// </summary>
    public bool HasRole(User user, UserRole requiredRole)
    {
        if (user == null)
            return false;

        return user.Role == requiredRole;
    }

    /// <summary>
    /// Checks if a user has admin role
    /// </summary>
    public bool IsAdmin(User user)
    {
        return HasRole(user, UserRole.Admin);
    }

    /// <summary>
    /// Checks if a user has at least the specified role level
    /// </summary>
    public bool HasMinimumRole(User user, UserRole minimumRole)
    {
        if (user == null || !user.IsActive)
            return false;

        return user.Role >= minimumRole;
    }

    /// <summary>
    /// Authorizes access to admin-only features
    /// </summary>
    public AuthorizationResult AuthorizeAdmin(User? user)
    {
        if (user == null)
        {
            return new AuthorizationResult
            {
                IsAuthorized = false,
                Message = "User not authenticated"
            };
        }

        if (!user.IsActive)
        {
            return new AuthorizationResult
            {
                IsAuthorized = false,
                Message = "Account is disabled"
            };
        }

        if (!IsAdmin(user))
        {
            return new AuthorizationResult
            {
                IsAuthorized = false,
                Message = "Admin access required"
            };
        }

        return new AuthorizationResult
        {
            IsAuthorized = true,
            Message = "Access granted"
        };
    }

    /// <summary>
    /// Authorizes access based on user ownership or admin role
    /// </summary>
    public AuthorizationResult AuthorizeUserOrAdmin(User? currentUser, int targetUserId)
    {
        if (currentUser == null)
        {
            return new AuthorizationResult
            {
                IsAuthorized = false,
                Message = "User not authenticated"
            };
        }

        if (!currentUser.IsActive)
        {
            return new AuthorizationResult
            {
                IsAuthorized = false,
                Message = "Account is disabled"
            };
        }

        // User can access their own data or admin can access any data
        if (currentUser.UserID == targetUserId || IsAdmin(currentUser))
        {
            return new AuthorizationResult
            {
                IsAuthorized = true,
                Message = "Access granted"
            };
        }

        return new AuthorizationResult
        {
            IsAuthorized = false,
            Message = "Access denied"
        };
    }

    /// <summary>
    /// Checks if user can perform an action based on role
    /// </summary>
    public bool CanPerformAction(User user, string action)
    {
        if (user == null || !user.IsActive)
            return false;

        return action.ToLower() switch
        {
            "view_users" => true, // All authenticated users
            "create_user" => IsAdmin(user),
            "delete_user" => IsAdmin(user),
            "edit_roles" => IsAdmin(user),
            "view_dashboard" => true,
            "admin_dashboard" => IsAdmin(user),
            _ => false
        };
    }
}

/// <summary>
/// Result of authorization check
/// </summary>
public class AuthorizationResult
{
    public bool IsAuthorized { get; set; }
    public string Message { get; set; } = string.Empty;
}
