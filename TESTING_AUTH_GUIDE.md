# Quick Start: Testing Authentication & Authorization

## Step 1: Start the Application

```bash
cd /home/ineag/Projects/SafeVault/SafeVault
dotnet run
```

The application will start at `https://localhost:5001` or `http://localhost:5000`

## Step 2: Access the Application

Open your browser and navigate to the application. You'll see:
- Welcome page with security features
- Login and Register buttons (since you're not logged in)

## Step 3: Create the First Admin User

### Option A: Register + Promote (Recommended)

1. Click **"Register"**
2. Fill in the form:
   - Username: `admin`
   - Email: `admin@safevault.local`
   - Password: `Admin123!` (or your secure password)
   - Confirm Password: `Admin123!`
3. Click **"Register"**
4. Open a terminal and run:
   ```bash
   mysql -u root -p safevault
   ```
5. Execute:
   ```sql
   UPDATE Users SET Role = 1 WHERE Username = 'admin';
   ```
6. Now you can log in as admin!

### Option B: Use SQL Script

```bash
mysql -u root -p safevault < /home/ineag/Projects/SafeVault/create_admin_user.sql
```

This creates an admin user:
- Username: `admin`
- Password: `Admin123!`

## Step 4: Test Admin Access

1. Go to **Login** page
2. Enter credentials:
   - Username: `admin`
   - Password: `Admin123!`
3. Click **"Login"**

You should see:
- Welcome message with your username
- **Admin Dashboard** card (red)
- Navigation menu showing:
  - My Profile
  - **User Management** (Admin only)
  - Logout button
  - Your username with red "Admin" badge

## Step 5: Test Admin Features

### Create Regular Users

1. Click **"User Management"** in navigation
2. Fill in the registration form:
   - Username: `john`
   - Email: `john@test.com`
   - Password: `User123!`
   - Role: **User**
3. Click **"Register User"**
4. The new user appears in the user list below

### Create Another Admin

1. In User Management, create another user with Role: **Admin**
2. This user will have full admin access

## Step 6: Test Regular User Access

1. Click **"Logout"**
2. Click **"Register"** and create a regular user:
   - Username: `testuser`
   - Email: `test@test.com`
   - Password: `Test123!`
3. Login with the new credentials

You should see:
- **User Dashboard** card (blue)
- Navigation menu WITHOUT "User Management"
- If you try to access `/users` directly, you'll see "Admin Access Required"

## Step 7: Test Access Control

### As Regular User (testuser):

✅ **Can Access:**
- Home page (`/`)
- My Profile (`/profile`)
- Counter (`/counter`)
- Weather (`/weather`)

❌ **Cannot Access:**
- User Management (`/users`) - Shows "Admin Access Required" message

### As Admin User (admin):

✅ **Can Access:**
- All pages including User Management
- Can create users with any role
- Can view all registered users

## Step 8: Test Features

### View Your Profile
1. Click **"My Profile"** in navigation
2. See your account details:
   - User ID
   - Username
   - Email
   - Role badge (User or Admin)
   - Account creation date
   - Permissions list

### User Management (Admin Only)
1. View all registered users in a table
2. See each user's:
   - ID, Username, Email
   - Role badge (User/Admin)
   - Status badge (Active/Inactive)
   - Creation date
3. Create new users with passwords
4. Choose role during creation

## Testing Checklist

- [ ] Navigate to home page without login → See register/login options
- [ ] Register a new user → Redirects to login
- [ ] Login with wrong password → Shows error message
- [ ] Login successfully → Redirects to home, shows welcome
- [ ] View profile page → Shows user details
- [ ] Try accessing `/users` as regular user → Blocked
- [ ] Logout → Returns to public home page
- [ ] Login as admin → See "User Management" in menu
- [ ] Access user management → Can view all users
- [ ] Create new user as admin → User appears in list
- [ ] Create admin user as admin → Admin user appears with badge
- [ ] Navigation menu updates based on role
- [ ] All 92 tests pass: `dotnet test`

## Troubleshooting

### Can't login?
- Check database is running: `systemctl status mysql`
- Verify user exists: `mysql -u root -p safevault -e "SELECT * FROM Users;"`
- Verify password hash is set

### "Access Denied" on all pages?
- Clear browser cache and cookies
- Restart application: `dotnet run`
- Re-login

### User Management not showing?
- Verify your role in database: `SELECT Username, Role FROM Users;`
- Role should be `1` for Admin, `0` for User
- Logout and login again

### Database errors?
- Run migrations: `dotnet ef database update`
- Check connection string in `appsettings.json`

## Security Features in Action

Watch for these security features:

1. **Password Hashing**: Passwords never shown, stored as BCrypt hashes
2. **Input Validation**: Try entering invalid username/email formats
3. **XSS Prevention**: Try entering `<script>alert('xss')</script>` in fields
4. **SQL Injection Prevention**: Try entering `' OR '1'='1` in login
5. **Role-Based Access**: Regular users can't access admin pages
6. **Session Management**: Login persists across page navigation

All these protections are active and tested!
