-- SafeVault MySQL Database Setup Script
-- Run this script to create the database and tables for SafeVault

-- Create database
CREATE DATABASE IF NOT EXISTS safevault
CHARACTER SET utf8mb4
COLLATE utf8mb4_unicode_ci;

USE safevault;

-- Create Users table
CREATE TABLE IF NOT EXISTS Users (
    UserID INT AUTO_INCREMENT PRIMARY KEY,
    Username VARCHAR(100) NOT NULL,
    Email VARCHAR(100) NOT NULL,
    UNIQUE KEY UK_Users_Username (Username),
    INDEX IDX_Users_Email (Email)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Verify table creation
SHOW TABLES;
DESCRIBE Users;

-- Optional: Create a dedicated user for the application (recommended for production)
-- CREATE USER IF NOT EXISTS 'safevault_user'@'localhost' IDENTIFIED BY 'your_secure_password';
-- GRANT SELECT, INSERT, UPDATE, DELETE ON safevault.* TO 'safevault_user'@'localhost';
-- FLUSH PRIVILEGES;
