# Authentication and Authorization Implementation

## Overview
SafeVault now includes a complete authentication and authorization system with role-based access control (RBAC).

## Components Created

### 1. Services
- **AuthStateService.cs** - Manages authentication state across the application
  - Tracks current logged-in user
  - Provides authentication status
  - Notifies components when auth state changes

### 2. Pages

#### Login Page (`/login`)
- Allows users to log in with username and password
- Validates credentials against BCrypt hashed passwords
- Redirects to home page after successful login
- Shows error messages for invalid credentials

#### Register Page (`/register`)
- Public registration page for new users
- Collects username, email, and password
- Password confirmation field
- All new registrations default to "User" role
- Only admins can create admin accounts (via User Management)

#### Profile Page (`/profile`)
- Shows user's personal information
- Displays user ID, username, email, role, status
- Shows account creation date and last login
- Lists permissions based on role
- Accessible only to authenticated users

#### User Management Page (`/users`) - ADMIN ONLY
- Protected route - only accessible by Admin role
- Create new users with any role (User or Admin)
- View all registered users
- Display user roles and status

### 3. Navigation Menu Updates
- Dynamic menu based on authentication state
- **Not Logged In:**
  - Home
  - Login
  - Register
  
- **Logged In (User role):**
  - Home
  - My Profile
  - Counter
  - Weather
  - Logout button
  
- **Logged In (Admin role):**
  - Home
  - My Profile
  - User Management *(Admin only)*
  - Counter
  - Weather
  - Logout button

- Shows current username and role badge in menu

### 4. Home Page Updates
- Shows different content based on authentication state
- **Not logged in:** Registration and login call-to-actions
- **Logged in as User:** Dashboard with link to profile
- **Logged in as Admin:** Dashboard with links to user management and profile

## Access Control Rules

### Public Routes (No Authentication Required)
- `/` - Home page
- `/login` - Login page
- `/register` - Registration page

### Authenticated Routes (Login Required)
- `/profile` - User profile (all authenticated users)
- `/counter` - Counter demo page
- `/weather` - Weather demo page

### Admin-Only Routes
- `/users` - User Management (Admin role only)

## Security Features

### Authentication
✅ BCrypt password hashing with salt  
✅ Password strength validation (8+ chars, uppercase, lowercase, digit, special char)  
✅ Secure login system  
✅ Session-based authentication state  

### Authorization
✅ Role-based access control (RBAC)  
✅ Two roles: User and Admin  
✅ Protected routes with access checks  
✅ UI elements hidden based on permissions  

### User Experience
✅ Automatic redirects for unauthorized access  
✅ Clear error messages  
✅ Visual feedback for authentication state  
✅ Role badges in navigation and user lists  

## How to Use

### First Time Setup

1. **Start the application:**
   ```bash
   cd SafeVault
   dotnet run
   ```

2. **Register the first admin user:**
   - Since there's no existing admin, you'll need to create one manually in the database
   - Or modify the Register page temporarily to allow admin registration

3. **Create admin user via database:**
   ```sql
   -- First, register a user normally via the UI, then update their role:
   UPDATE Users SET Role = 1 WHERE Username = 'yourusername';
   ```
   (Role: 0 = User, 1 = Admin)

4. **Log in as admin** and use User Management to create other users

### Normal Usage Flow

1. **Visit the application** - Shows welcome page with login/register options
2. **Register an account** - Creates new user with "User" role
3. **Log in** - Authenticate with username and password
4. **View profile** - See your account details
5. **Admin users** can access User Management to create/view all users

### Testing Different Roles

1. **As a User:**
   - Can access: Home, Profile, Counter, Weather
   - Cannot access: User Management
   - Navigation menu shows "My Profile" only

2. **As an Admin:**
   - Can access: All pages including User Management
   - Can create users with any role
   - Can view all users
   - Navigation menu shows "User Management" option

## Session Management

- Authentication state is maintained in memory (AuthStateService)
- State is scoped per user session
- Logging out clears the authentication state
- Page navigation preserves login state during session

## Future Enhancements

Consider adding:
- [ ] Persistent sessions (cookies/tokens)
- [ ] Password reset functionality
- [ ] Email verification
- [ ] Account lockout after failed login attempts
- [ ] Audit log for admin actions
- [ ] User deactivation/deletion
- [ ] Password change functionality
- [ ] Session timeout

## Testing

All existing tests (92 tests) continue to pass. The authentication/authorization layer is built on top of the existing secure foundation:
- Input validation
- SQL injection prevention
- XSS protection
- BCrypt password hashing
- RBAC authorization

Run tests:
```bash
dotnet test
```

## Security Notes

⚠️ **Important:** The current implementation uses in-memory session state, which means:
- Users will be logged out when the application restarts
- Not suitable for production without persistent session storage
- Consider implementing JWT tokens or ASP.NET Core Identity for production

✅ **What's secure:**
- Passwords are hashed with BCrypt
- Input validation prevents injection attacks
- Authorization checks prevent unauthorized access
- Role-based permissions are enforced
