using NUnit.Framework;
using SafeVault.Services;

namespace SafeVault.Tests;

/// <summary>
/// Tests for password hashing and verification using BCrypt
/// </summary>
[TestFixture]
public class TestPasswordHashing
{
    private PasswordHashingService _passwordService = null!;

    [SetUp]
    public void Setup()
    {
        _passwordService = new PasswordHashingService();
    }

    #region Password Hashing Tests

    [Test]
    public void TestHashPassword_GeneratesValidHash()
    {
        // Arrange
        var password = "SecurePass123!";

        // Act
        var hash = _passwordService.HashPassword(password);

        // Assert
        Assert.That(hash, Is.Not.Null);
        Assert.That(hash, Is.Not.Empty);
        Assert.That(hash.Length, Is.GreaterThan(50)); // BCrypt hashes are typically 60 chars
        Assert.That(hash, Does.StartWith("$2")); // BCrypt identifier
    }

    [Test]
    public void TestHashPassword_GeneratesDifferentHashesForSamePassword()
    {
        // Arrange
        var password = "SecurePass123!";

        // Act
        var hash1 = _passwordService.HashPassword(password);
        var hash2 = _passwordService.HashPassword(password);

        // Assert: Hashes should be different due to random salt
        Assert.That(hash1, Is.Not.EqualTo(hash2));
    }

    [Test]
    public void TestHashPassword_EmptyPassword_ThrowsException()
    {
        // Arrange
        var emptyPassword = "";

        // Act & Assert
        Assert.Throws<ArgumentException>(() => _passwordService.HashPassword(emptyPassword));
    }

    #endregion

    #region Password Verification Tests

    [Test]
    public void TestVerifyPassword_CorrectPassword_ReturnsTrue()
    {
        // Arrange
        var password = "SecurePass123!";
        var hash = _passwordService.HashPassword(password);

        // Act
        var result = _passwordService.VerifyPassword(password, hash);

        // Assert
        Assert.That(result, Is.True);
    }

    [Test]
    public void TestVerifyPassword_IncorrectPassword_ReturnsFalse()
    {
        // Arrange
        var correctPassword = "SecurePass123!";
        var wrongPassword = "WrongPass456!";
        var hash = _passwordService.HashPassword(correctPassword);

        // Act
        var result = _passwordService.VerifyPassword(wrongPassword, hash);

        // Assert
        Assert.That(result, Is.False);
    }

    [Test]
    public void TestVerifyPassword_EmptyPassword_ReturnsFalse()
    {
        // Arrange
        var password = "SecurePass123!";
        var hash = _passwordService.HashPassword(password);

        // Act
        var result = _passwordService.VerifyPassword("", hash);

        // Assert
        Assert.That(result, Is.False);
    }

    [Test]
    public void TestVerifyPassword_InvalidHash_ReturnsFalse()
    {
        // Arrange
        var password = "SecurePass123!";
        var invalidHash = "invalid_hash_format";

        // Act
        var result = _passwordService.VerifyPassword(password, invalidHash);

        // Assert
        Assert.That(result, Is.False);
    }

    #endregion

    #region Password Strength Validation Tests

    [Test]
    public void TestPasswordStrength_ValidPassword_Passes()
    {
        // Arrange
        var strongPassword = "SecurePass123!";

        // Act
        var result = _passwordService.ValidatePasswordStrength(strongPassword);

        // Assert
        Assert.That(result.IsValid, Is.True);
        Assert.That(result.ErrorMessage, Is.Null);
    }

    [Test]
    public void TestPasswordStrength_TooShort_Fails()
    {
        // Arrange
        var shortPassword = "Pass1!";

        // Act
        var result = _passwordService.ValidatePasswordStrength(shortPassword);

        // Assert
        Assert.That(result.IsValid, Is.False);
        Assert.That(result.ErrorMessage, Does.Contain("8 characters"));
    }

    [Test]
    public void TestPasswordStrength_NoUppercase_Fails()
    {
        // Arrange
        var password = "password123!";

        // Act
        var result = _passwordService.ValidatePasswordStrength(password);

        // Assert
        Assert.That(result.IsValid, Is.False);
        Assert.That(result.ErrorMessage, Does.Contain("uppercase"));
    }

    [Test]
    public void TestPasswordStrength_NoLowercase_Fails()
    {
        // Arrange
        var password = "PASSWORD123!";

        // Act
        var result = _passwordService.ValidatePasswordStrength(password);

        // Assert
        Assert.That(result.IsValid, Is.False);
        Assert.That(result.ErrorMessage, Does.Contain("lowercase"));
    }

    [Test]
    public void TestPasswordStrength_NoDigit_Fails()
    {
        // Arrange
        var password = "SecurePass!";

        // Act
        var result = _passwordService.ValidatePasswordStrength(password);

        // Assert
        Assert.That(result.IsValid, Is.False);
        Assert.That(result.ErrorMessage, Does.Contain("digit"));
    }

    [Test]
    public void TestPasswordStrength_NoSpecialChar_Fails()
    {
        // Arrange
        var password = "SecurePass123";

        // Act
        var result = _passwordService.ValidatePasswordStrength(password);

        // Assert
        Assert.That(result.IsValid, Is.False);
        Assert.That(result.ErrorMessage, Does.Contain("special character"));
    }

    [Test]
    public void TestPasswordStrength_EmptyPassword_Fails()
    {
        // Arrange
        var password = "";

        // Act
        var result = _passwordService.ValidatePasswordStrength(password);

        // Assert
        Assert.That(result.IsValid, Is.False);
        Assert.That(result.ErrorMessage, Does.Contain("empty"));
    }

    [Test]
    public void TestPasswordStrength_TooLong_Fails()
    {
        // Arrange
        var longPassword = new string('A', 101) + "123!a";

        // Act
        var result = _passwordService.ValidatePasswordStrength(longPassword);

        // Assert
        Assert.That(result.IsValid, Is.False);
        Assert.That(result.ErrorMessage, Does.Contain("100 characters"));
    }

    #endregion

    #region Security Tests

    [Test]
    public void TestPasswordHashing_ResistsBruteForce()
    {
        // This test verifies that BCrypt is slow enough to resist brute force
        // BCrypt work factor of 12 should take noticeable time

        // Arrange
        var password = "SecurePass123!";
        var startTime = DateTime.UtcNow;

        // Act
        var hash = _passwordService.HashPassword(password);
        var endTime = DateTime.UtcNow;

        // Assert: Should take at least some milliseconds (BCrypt is intentionally slow)
        var duration = endTime - startTime;
        Assert.That(duration.TotalMilliseconds, Is.GreaterThan(10));
        Assert.That(hash, Is.Not.Null);
    }

    [Test]
    public void TestPasswordHashing_SaltIsRandom()
    {
        // Verify that each hash has a unique salt
        // Arrange
        var password = "SecurePass123!";
        var hashes = new HashSet<string>();

        // Act: Generate multiple hashes
        for (int i = 0; i < 10; i++)
        {
            var hash = _passwordService.HashPassword(password);
            hashes.Add(hash);
        }

        // Assert: All hashes should be unique
        Assert.That(hashes.Count, Is.EqualTo(10));
    }

    #endregion
}
