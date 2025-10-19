using NUnit.Framework;
using SafeVault.Services;

namespace SafeVault.Tests;

/// <summary>
/// Tests for input validation to prevent XSS and SQL injection attacks
/// </summary>
[TestFixture]
public class TestInputValidation
{
    private InputValidationService _validationService = null!;

    [SetUp]
    public void Setup()
    {
        _validationService = new InputValidationService();
    }

    #region SQL Injection Tests

    [Test]
    public void TestForSQLInjection_SimpleInjection()
    {
        // Arrange: Classic SQL injection attempt
        var maliciousUsername = "admin' OR '1'='1";

        // Act
        var result = _validationService.ValidateUsername(maliciousUsername);

        // Assert: Should be rejected due to dangerous patterns or format
        Assert.That(result.IsValid, Is.False, "SQL injection attempt should be blocked");
        Assert.That(result.ErrorMessage, Is.Not.Null.And.Not.Empty, "Should have an error message");
    }

    [Test]
    public void TestForSQLInjection_UnionAttack()
    {
        // Arrange: UNION-based SQL injection
        var maliciousInput = "admin' UNION SELECT * FROM Users--";

        // Act
        var result = _validationService.ValidateUsername(maliciousInput);

        // Assert
        Assert.That(result.IsValid, Is.False, "UNION SQL injection should be blocked");
    }

    [Test]
    public void TestForSQLInjection_DropTable()
    {
        // Arrange: Destructive SQL injection
        var maliciousInput = "admin'; DROP TABLE Users;--";

        // Act
        var result = _validationService.ValidateUsername(maliciousInput);

        // Assert
        Assert.That(result.IsValid, Is.False, "DROP TABLE injection should be blocked");
    }

    [Test]
    public void TestForSQLInjection_CommentAttack()
    {
        // Arrange: Comment-based SQL injection
        var maliciousInput = "admin'--";

        // Act
        var result = _validationService.ValidateUsername(maliciousInput);

        // Assert
        Assert.That(result.IsValid, Is.False, "Comment injection should be blocked");
    }

    [Test]
    public void TestForSQLInjection_BooleanAttack()
    {
        // Arrange: Boolean-based SQL injection
        var maliciousInput = "admin' AND '1'='1";

        // Act
        var result = _validationService.ValidateUsername(maliciousInput);

        // Assert
        Assert.That(result.IsValid, Is.False, "Boolean SQL injection should be blocked");
    }

    [Test]
    public void TestForSQLInjection_DeleteAttack()
    {
        // Arrange: DELETE injection attempt
        var maliciousInput = "admin'; DELETE FROM Users WHERE '1'='1";

        // Act
        var result = _validationService.ValidateUsername(maliciousInput);

        // Assert
        Assert.That(result.IsValid, Is.False, "DELETE injection should be blocked");
    }

    #endregion

    #region XSS Tests

    [Test]
    public void TestForXSS_BasicScriptTag()
    {
        // Arrange: Basic XSS attack with script tag
        var maliciousInput = "<script>alert('XSS')</script>";

        // Act
        var result = _validationService.ValidateUsername(maliciousInput);

        // Assert
        Assert.That(result.IsValid, Is.False, "Script tag XSS should be blocked");
    }

    [Test]
    public void TestForXSS_JavaScriptProtocol()
    {
        // Arrange: JavaScript protocol XSS
        var maliciousInput = "javascript:alert('XSS')";

        // Act
        var result = _validationService.ValidateEmail(maliciousInput);

        // Assert
        Assert.That(result.IsValid, Is.False, "JavaScript protocol XSS should be blocked");
    }

    [Test]
    public void TestForXSS_OnErrorAttribute()
    {
        // Arrange: Event handler XSS
        var maliciousInput = "<img src=x onerror=alert('XSS')>";

        // Act
        var result = _validationService.ValidateUsername(maliciousInput);

        // Assert
        Assert.That(result.IsValid, Is.False, "Event handler XSS should be blocked");
    }

    [Test]
    public void TestForXSS_OnLoadAttribute()
    {
        // Arrange: onload event XSS
        var maliciousInput = "<body onload=alert('XSS')>";

        // Act
        var result = _validationService.ValidateUsername(maliciousInput);

        // Assert
        Assert.That(result.IsValid, Is.False, "onload XSS should be blocked");
    }

    [Test]
    public void TestForXSS_EvalFunction()
    {
        // Arrange: eval() based XSS
        var maliciousInput = "eval(alert('XSS'))";

        // Act
        var result = _validationService.ValidateUsername(maliciousInput);

        // Assert
        Assert.That(result.IsValid, Is.False, "eval() XSS should be blocked");
    }

    [Test]
    public void TestForXSS_HTMLEncoding()
    {
        // Arrange: Test that valid input with special chars gets HTML encoded
        var input = "user<>&\"'";

        // Act
        var sanitized = _validationService.SanitizeInput(input);

        // Assert
        Assert.That(sanitized, Does.Contain("&lt;"), "< should be encoded");
        Assert.That(sanitized, Does.Contain("&gt;"), "> should be encoded");
        Assert.That(sanitized, Does.Contain("&amp;"), "& should be encoded");
    }

    #endregion

    #region Valid Input Tests

    [Test]
    public void TestValidUsername_Success()
    {
        // Arrange
        var validUsername = "john_doe123";

        // Act
        var result = _validationService.ValidateUsername(validUsername);

        // Assert
        Assert.That(result.IsValid, Is.True, "Valid username should pass validation");
        Assert.That(result.SanitizedValue, Is.Not.Null);
    }

    [Test]
    public void TestValidEmail_Success()
    {
        // Arrange
        var validEmail = "user@example.com";

        // Act
        var result = _validationService.ValidateEmail(validEmail);

        // Assert
        Assert.That(result.IsValid, Is.True, "Valid email should pass validation");
        Assert.That(result.SanitizedValue, Is.Not.Null);
    }

    [Test]
    public void TestEmptyUsername_Fails()
    {
        // Arrange
        var emptyUsername = "";

        // Act
        var result = _validationService.ValidateUsername(emptyUsername);

        // Assert
        Assert.That(result.IsValid, Is.False, "Empty username should fail");
    }

    [Test]
    public void TestInvalidEmailFormat_Fails()
    {
        // Arrange
        var invalidEmail = "notanemail";

        // Act
        var result = _validationService.ValidateEmail(invalidEmail);

        // Assert
        Assert.That(result.IsValid, Is.False, "Invalid email format should fail");
    }

    [Test]
    public void TestUsernameTooShort_Fails()
    {
        // Arrange
        var shortUsername = "ab";

        // Act
        var result = _validationService.ValidateUsername(shortUsername);

        // Assert
        Assert.That(result.IsValid, Is.False, "Username shorter than 3 chars should fail");
    }

    [Test]
    public void TestUsernameWithSpecialChars_Fails()
    {
        // Arrange
        var usernameWithSpecialChars = "user@name!";

        // Act
        var result = _validationService.ValidateUsername(usernameWithSpecialChars);

        // Assert
        Assert.That(result.IsValid, Is.False, "Username with special characters should fail");
    }

    #endregion

    #region Sanitization Tests

    [Test]
    public void TestSanitizeInput_RemovesNullBytes()
    {
        // Arrange
        var inputWithNullByte = "user\0name";

        // Act
        var sanitized = _validationService.SanitizeInput(inputWithNullByte);

        // Assert - After HTML encoding and null byte removal, result should not contain \0
        Assert.That(sanitized, Is.EqualTo("username"), "Null bytes should be removed and result should be 'username'");
    }

    [Test]
    public void TestSanitizeInput_TrimsWhitespace()
    {
        // Arrange
        var inputWithWhitespace = "  username  ";

        // Act
        var sanitized = _validationService.SanitizeInput(inputWithWhitespace);

        // Assert
        Assert.That(sanitized, Is.EqualTo("username"), "Whitespace should be trimmed");
    }

    #endregion
}
