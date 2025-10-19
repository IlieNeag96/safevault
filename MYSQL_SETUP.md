# MySQL Database Setup for SafeVault

## Prerequisites
- MySQL Server installed and running
- MySQL command-line client or MySQL Workbench

## Quick Setup

### Option 1: Automatic Database Creation (Recommended for Development)

The application will automatically create the database and tables on first run using Entity Framework Core migrations.

Just make sure MySQL is running and update the connection string if needed.

### Option 2: Manual Database Setup

1. **Connect to MySQL:**
```bash
mysql -u root -p
```

2. **Run the setup script:**
```bash
mysql -u root -p < database_setup.sql
```

Or manually:
```sql
CREATE DATABASE safevault CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE safevault;

CREATE TABLE Users (
    UserID INT AUTO_INCREMENT PRIMARY KEY,
    Username VARCHAR(100) NOT NULL,
    Email VARCHAR(100) NOT NULL,
    UNIQUE KEY UK_Users_Username (Username),
    INDEX IDX_Users_Email (Email)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
```

## Configuration

### 1. Update Connection String

Edit the connection string in `appsettings.json` or `appsettings.Development.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=safevault;User=root;Password=YOUR_PASSWORD;"
  }
}
```

**Connection String Parameters:**
- `Server` - MySQL server address (default: localhost)
- `Database` - Database name (safevault)
- `User` - MySQL username (default: root)
- `Password` - Your MySQL password
- `Port` - MySQL port (default: 3306, optional)

### 2. Common Connection String Examples

**Local MySQL with root user:**
```
Server=localhost;Database=safevault;User=root;Password=mypassword;
```

**MySQL with custom port:**
```
Server=localhost;Port=3307;Database=safevault;User=root;Password=mypassword;
```

**Remote MySQL server:**
```
Server=192.168.1.100;Database=safevault;User=safevault_user;Password=securepassword;
```

**With SSL (recommended for production):**
```
Server=localhost;Database=safevault;User=root;Password=mypassword;SslMode=Required;
```

## Security Best Practices

### For Production:

1. **Create a dedicated database user:**
```sql
CREATE USER 'safevault_user'@'localhost' IDENTIFIED BY 'strong_password_here';
GRANT SELECT, INSERT, UPDATE, DELETE ON safevault.* TO 'safevault_user'@'localhost';
FLUSH PRIVILEGES;
```

2. **Update your connection string:**
```json
"DefaultConnection": "Server=localhost;Database=safevault;User=safevault_user;Password=strong_password_here;"
```

3. **Use environment variables or secrets management:**

Instead of storing passwords in appsettings.json, use:

**User Secrets (Development):**
```bash
cd SafeVault
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=safevault;User=root;Password=yourpassword;"
```

**Environment Variables (Production):**
```bash
export ConnectionStrings__DefaultConnection="Server=localhost;Database=safevault;User=safevault_user;Password=securepassword;"
```

## Verify MySQL is Running

### Linux/macOS:
```bash
# Check if MySQL is running
sudo systemctl status mysql
# or
sudo service mysql status

# Start MySQL if not running
sudo systemctl start mysql
# or
sudo service mysql start
```

### Windows:
```cmd
# Check MySQL service status
net start | findstr MySQL

# Start MySQL service
net start MySQL80
```

## Testing the Connection

After updating the connection string, run the application:

```bash
cd /home/ineag/Projects/SafeVault/SafeVault
dotnet run
```

The application will:
1. Connect to MySQL
2. Automatically create the database if it doesn't exist
3. Create the Users table with proper schema
4. Start the web server

Check the console output for any connection errors.

## Troubleshooting

### "Unable to connect to any of the specified MySQL hosts"
- Verify MySQL is running: `sudo systemctl status mysql`
- Check the server address in connection string
- Verify port 3306 is open

### "Access denied for user"
- Check username and password in connection string
- Verify user has permissions: `SHOW GRANTS FOR 'root'@'localhost';`

### "Unknown database 'safevault'"
- The application should create it automatically
- Or manually create: `CREATE DATABASE safevault;`

### "Table 'safevault.Users' doesn't exist"
- The application creates tables automatically via EF Core
- Or run the database_setup.sql script

### Connection timeout
- Increase timeout in connection string: `Connection Timeout=30;`
- Check MySQL max_connections setting

## Migration to MySQL Complete! ✅

Your SafeVault application now uses MySQL instead of SQLite. The benefits include:

- ✅ Better performance for multiple concurrent users
- ✅ More robust transaction handling
- ✅ Better suited for production environments
- ✅ Advanced indexing and query optimization
- ✅ Proper user/permission management
- ✅ Better backup and recovery options

## Database Structure

```
safevault (Database)
└── Users (Table)
    ├── UserID (INT, PRIMARY KEY, AUTO_INCREMENT)
    ├── Username (VARCHAR(100), NOT NULL, UNIQUE)
    └── Email (VARCHAR(100), NOT NULL)
```

## Next Steps

1. Update your MySQL root password if using default
2. Run the application: `dotnet run`
3. Navigate to http://localhost:5000/users
4. Register test users to verify database connectivity
5. Check MySQL to see the data: `SELECT * FROM safevault.Users;`

Enjoy your MySQL-powered SafeVault application! 🔒
