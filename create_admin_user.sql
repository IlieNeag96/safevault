-- Script to create the first admin user in SafeVault
-- Run this after registering a user through the UI

-- Option 1: Promote an existing user to admin
-- Replace 'yourusername' with the actual username you registered
UPDATE Users 
SET Role = 1 
WHERE Username = 'yourusername';

-- Option 2: Insert a new admin user directly (less secure, use only for initial setup)
-- Note: This inserts a user with password "Admin123!" (BCrypt hashed)
-- You should change this password immediately after logging in
INSERT INTO Users (Username, Email, PasswordHash, Role, IsActive, CreatedAt)
VALUES (
    'admin',
    'admin@safevault.local',
    '$2a$12$LQCv3klVvH.jH5BKqC8MZOXx3Y8CjPvQxMvP8F.xKpG1xPGxqQJmO', -- Password: Admin123!
    1, -- Admin role
    1, -- Active
    NOW()
);

-- Option 3: Check existing users and their roles
SELECT UserID, Username, Email, Role, IsActive, CreatedAt
FROM Users
ORDER BY UserID;

-- Role values:
-- 0 = User
-- 1 = Admin
