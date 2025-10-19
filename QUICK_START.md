# Quick Start Guide

## Prerequisites

1. **MySQL Server** must be installed and running
2. **.NET 9.0 SDK** must be installed

### Check MySQL Status
```bash
# Linux/macOS
sudo systemctl status mysql

# Windows
net start | findstr MySQL
```

## Configuration

### Update MySQL Connection String

**Option 1: Edit appsettings.json**
Edit `/home/ineag/Projects/SafeVault/SafeVault/appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=safevault;User=root;Password=YOUR_MYSQL_PASSWORD;"
  }
}
```

**Option 2: Use User Secrets (Recommended)**
```bash
cd /home/ineag/Projects/SafeVault/SafeVault
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=safevault;User=root;Password=yourpassword;"
```

## Running the Application

```bash
# Navigate to the SafeVault directory
cd /home/ineag/Projects/SafeVault/SafeVault

# Run the application
dotnet run
```

The application will start and display URLs like:
- https://localhost:5001
- http://localhost:5000

Open your browser and navigate to either URL.

## Running the Tests

```bash
# Navigate to the solution directory
cd /home/ineag/Projects/SafeVault

# Run all tests
dotnet test

# Run with detailed output
dotnet test --verbosity detailed

# List all tests
dotnet test --list-tests
```

## Testing the Security Features

### 1. Test Valid User Registration
- Go to http://localhost:5000/users
- Enter username: `john_doe`
- Enter email: `john@example.com`
- Click Submit
- ✅ User should be created successfully

### 2. Test SQL Injection Protection
- Try username: `admin' OR '1'='1`
- ❌ Should be rejected with validation error

### 3. Test XSS Protection
- Try username: `<script>alert('XSS')</script>`
- ❌ Should be rejected with validation error

### 4. Test Invalid Formats
- Try username: `ab` (too short)
- Try email: `notanemail` (invalid format)
- ❌ Both should be rejected

## Project Files Overview

### Core Implementation
- `SafeVault/Models/User.cs` - User entity
- `SafeVault/Services/InputValidationService.cs` - Input validation
- `SafeVault/Services/UserService.cs` - Database operations
- `SafeVault/Data/ApplicationDbContext.cs` - Database context

### User Interface
- `SafeVault/Components/Pages/Home.razor` - Home page
- `SafeVault/Components/Pages/UserManagement.razor` - User registration

### Tests
- `SafeVault.Tests/TestInputValidation.cs` - 19 validation tests
- `SafeVault.Tests/TestUserService.cs` - 14 database tests

### Documentation
- `README.md` - Full documentation
- `IMPLEMENTATION_SUMMARY.md` - Detailed implementation summary
- `SafeVault/instructions.txt` - Original requirements

## Database

The application uses MySQL database:
- Database name: `safevault`
- The database and tables are automatically created on first run
- Connection string is configured in `appsettings.json`

For detailed MySQL setup instructions, see [MYSQL_SETUP.md](MYSQL_SETUP.md)

## Stopping the Application

Press `Ctrl+C` in the terminal where the application is running.

## Troubleshooting

### Port Already in Use
If ports 5000/5001 are in use, the application will automatically find available ports.

### Database Locked
If you get a database locked error, make sure only one instance is running.

### Build Errors
```bash
# Clean and rebuild
dotnet clean
dotnet build
```

## Features to Explore

1. **Home Page** (/) - Overview of security features
2. **User Management** (/users) - Register and view users
3. **Tests** - Run `dotnet test` to see all security tests pass

## Security Features Demonstrated

✅ Input validation (regex-based)
✅ XSS prevention (HTML encoding)
✅ SQL injection prevention (parameterized queries)
✅ Dangerous pattern detection
✅ Comprehensive testing (33 tests)

Enjoy exploring the SafeVault secure application!
