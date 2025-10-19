using SafeVault.Models;

namespace SafeVault.Services;

/// <summary>
/// Service for managing authentication state across the application
/// </summary>
public class AuthStateService
{
    private User? _currentUser;
    
    public event Action? OnAuthStateChanged;

    public User? CurrentUser => _currentUser;
    
    public bool IsAuthenticated => _currentUser != null;
    
    public bool IsAdmin => _currentUser?.Role == UserRole.Admin;

    public void Login(User user)
    {
        _currentUser = user;
        NotifyAuthStateChanged();
    }

    public void Logout()
    {
        _currentUser = null;
        NotifyAuthStateChanged();
    }

    private void NotifyAuthStateChanged()
    {
        OnAuthStateChanged?.Invoke();
    }
}
