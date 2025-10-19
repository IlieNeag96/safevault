# SafeVault - Secure Web Application

SafeVault is a secure web application built with ASP.NET Core Blazor that demonstrates best practices for preventing common security vulnerabilities such as SQL injection and Cross-Site Scripting (XSS).

## 🔒 Security Features

### 1. Input Validation
- **Regex-based validation** for usernames and emails
- **Pattern detection** to block dangerous characters and SQL keywords
- **Length restrictions** to prevent buffer overflow attacks
- **HTML encoding** to neutralize XSS attempts

### 2. SQL Injection Prevention
- **Entity Framework Core** with automatic parameterized queries
- **No raw SQL** execution with user input
- **Input sanitization** before database operations
- **Validation layer** that rejects malicious patterns

### 3. XSS Protection
- **HTML encoding** of all user inputs
- **Content Security Policy** ready architecture
- **Script tag detection** and blocking
- **Event handler** prevention (onerror, onload, etc.)

## 🏗️ Architecture

```
SafeVault/
├── Models/              # Data models
│   └── User.cs
├── Data/                # Database context
│   └── ApplicationDbContext.cs
├── Services/            # Business logic
│   ├── InputValidationService.cs
│   └── UserService.cs
└── Components/
    └── Pages/
        ├── Home.razor
        └── UserManagement.razor

SafeVault.Tests/         # Security tests
├── TestInputValidation.cs
└── TestUserService.cs
```

## 🧪 Testing

The project includes comprehensive security tests:

### Input Validation Tests
- SQL injection pattern detection
- XSS attack prevention
- Valid input acceptance
- Edge case handling

### Database Security Tests
- Parameterized query verification
- SQL injection resistance
- CRUD operation security
- Duplicate prevention

### Running Tests

```bash
# Navigate to the solution directory
cd /home/ineag/Projects/SafeVault

# Run all tests
dotnet test

# Run with detailed output
dotnet test --logger "console;verbosity=detailed"

# Run specific test class
dotnet test --filter "TestInputValidation"
```

## 🚀 Getting Started

### Prerequisites
- .NET 9.0 SDK
- MySQL Server (5.7 or higher)

### Installation

```bash
# Restore dependencies
dotnet restore

# Build the project
dotnet build

# Run the application
cd SafeVault
dotnet run
```

The application will be available at `https://localhost:5001` or `http://localhost:5000`

### Database Setup

The application uses MySQL database. 

**Quick Setup (Automatic):**
The application will automatically create the database and tables on first run.

**Manual Setup (Optional):**
See [MYSQL_SETUP.md](MYSQL_SETUP.md) for detailed MySQL configuration instructions.

**Configure Connection String:**
Edit `appsettings.json` or use user secrets:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=safevault;User=root;Password=YOUR_PASSWORD;"
  }
}
```

**Using User Secrets (Recommended for Development):**
```bash
cd SafeVault
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=safevault;User=root;Password=yourpassword;"
```

## 📋 Implementation Details

### Step 1: Input Validation

The `InputValidationService` class provides:
- Username validation (3-50 chars, alphanumeric + underscore)
- Email validation (standard email format)
- Dangerous pattern detection (SQL keywords, script tags, etc.)
- HTML encoding for XSS prevention

```csharp
var validation = _validationService.ValidateUsername(username);
if (!validation.IsValid)
{
    return Result<User>.Failure(validation.ErrorMessage!);
}
```

### Step 2: Parameterized Queries

Entity Framework Core automatically uses parameterized queries:

```csharp
// Safe from SQL injection - EF Core uses parameters
var user = await _context.Users
    .FirstOrDefaultAsync(u => u.Username == validatedUsername);
```

### Step 3: Security Testing

Unit tests simulate real attacks:

```csharp
[Test]
public void TestForSQLInjection_SimpleInjection()
{
    var maliciousUsername = "admin' OR '1'='1";
    var result = _validationService.ValidateUsername(maliciousUsername);
    Assert.That(result.IsValid, Is.False);
}
```

## 🛡️ Security Best Practices Implemented

1. **Defense in Depth**: Multiple layers of security (validation, encoding, parameterization)
2. **Fail Secure**: Rejects suspicious input rather than trying to "fix" it
3. **Principle of Least Privilege**: Database access through controlled service layer
4. **Input Validation**: Whitelist approach (define what's allowed)
5. **Output Encoding**: All user data is encoded before display
6. **Prepared Statements**: No string concatenation in queries

## 🧩 Key Components

### InputValidationService
Validates and sanitizes all user inputs using:
- Regular expressions for format validation
- Pattern matching for dangerous content
- HTML encoding for XSS prevention

### UserService
Secure CRUD operations with:
- Validation before all database operations
- Parameterized queries via EF Core
- Proper error handling
- Transaction safety

### ApplicationDbContext
EF Core database context with:
- Entity configuration
- Migration support
- In-memory database support for testing

## 📊 Test Coverage

The test suite covers:
- ✅ 6 SQL injection attack patterns
- ✅ 6 XSS attack patterns
- ✅ 10 input validation scenarios
- ✅ 8 database operation security tests
- ✅ Edge cases and error conditions

## 🔍 Attack Scenarios Tested

### SQL Injection
- Classic injection (`' OR '1'='1`)
- UNION attacks
- DROP TABLE attempts
- Comment-based injection
- Boolean-based injection
- DELETE/UPDATE injection

### Cross-Site Scripting (XSS)
- Script tag injection
- JavaScript protocol
- Event handler attributes (onerror, onload)
- eval() function injection
- HTML encoding verification

## 📝 License

This is a demonstration project for educational purposes.

## 🤝 Contributing

This project demonstrates secure coding practices. Feel free to use it as a reference for building secure web applications.

## ⚠️ Important Notes

- This is a demonstration application showing security best practices
- Always keep dependencies updated
- Perform regular security audits
- Follow OWASP guidelines for production applications
- Implement additional security measures for production (HTTPS, rate limiting, CSRF protection, etc.)
