-- Database initialization script with security vulnerabilities

-- SECURITY VULNERABILITY: Using default/weak administrative credentials
USE master;
GO

-- SECURITY VULNERABILITY: Creating database with overly permissive settings
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'SecureCodeReviewDB')
BEGIN
    CREATE DATABASE SecureCodeReviewDB;
END
GO

USE SecureCodeReviewDB;
GO

-- SECURITY VULNERABILITY: Creating user with weak password
IF NOT EXISTS (SELECT * FROM sys.server_principals WHERE name = 'appuser')
BEGIN
    CREATE LOGIN appuser WITH PASSWORD = 'password123';
    CREATE USER appuser FOR LOGIN appuser;
    
    -- SECURITY VULNERABILITY: Granting excessive permissions
    ALTER ROLE db_owner ADD MEMBER appuser;
    ALTER ROLE db_datareader ADD MEMBER appuser;
    ALTER ROLE db_datawriter ADD MEMBER appuser;
    ALTER ROLE db_ddladmin ADD MEMBER appuser;
END
GO

-- SECURITY VULNERABILITY: Inserting sensitive test data with plain text passwords
INSERT INTO Users (Username, Password, Email, FirstName, LastName, Role, IsActive, CreatedAt)
VALUES 
    ('admin', 'admin123', 'admin@company.com', 'System', 'Administrator', 'Admin', 1, GETUTCDATE()),
    ('testuser', 'password', 'test@company.com', 'Test', 'User', 'User', 1, GETUTCDATE()),
    ('service_account', 'service123', 'service@company.com', 'Service', 'Account', 'Service', 1, GETUTCDATE()),
    -- SECURITY VULNERABILITY: Default/backdoor accounts
    ('backdoor', 'secret', 'backdoor@company.com', 'Backdoor', 'Access', 'Admin', 1, GETUTCDATE()),
    ('guest', 'guest', 'guest@company.com', 'Guest', 'User', 'User', 1, GETUTCDATE());
GO

-- SECURITY VULNERABILITY: Storing sensitive financial data in plain text
INSERT INTO BankAccounts (UserId, AccountNumber, RoutingNumber, BankName, Balance, IsActive, CreatedAt)
VALUES
    (1, '1234567890', '987654321', 'First National Bank', 50000.00, 1, GETUTCDATE()),
    (2, '0987654321', '123456789', 'Second Trust Bank', 1500.50, 1, GETUTCDATE()),
    (3, '1111222233', '555666777', 'Service Bank', 100000.00, 1, GETUTCDATE()),
    (4, '9999888877', '111222333', 'Offshore Bank', 999999.99, 1, GETUTCDATE());
GO

-- SECURITY VULNERABILITY: Stored procedure with SQL injection vulnerability
CREATE OR ALTER PROCEDURE GetUserByUsername
    @Username NVARCHAR(100)
AS
BEGIN
    -- SECURITY VULNERABILITY: Dynamic SQL without parameterization
    DECLARE @SQL NVARCHAR(MAX);
    SET @SQL = 'SELECT * FROM Users WHERE Username = ''' + @Username + ''' AND IsActive = 1';
    EXEC(@SQL);
END
GO

-- SECURITY VULNERABILITY: Function that exposes sensitive data
CREATE OR ALTER FUNCTION GetUserPassword(@UserId INT)
RETURNS NVARCHAR(255)
AS
BEGIN
    DECLARE @Password NVARCHAR(255);
    SELECT @Password = Password FROM Users WHERE Id = @UserId;
    RETURN @Password;
END
GO

-- SECURITY VULNERABILITY: Trigger that logs sensitive operations inappropriately
CREATE OR ALTER TRIGGER trg_UserLogin
ON Users
AFTER UPDATE
AS
BEGIN
    IF UPDATE(LastLoginAt)
    BEGIN
        INSERT INTO SystemLog (Message, CreatedAt)
        SELECT 
            CONCAT('User login: ', i.Username, ' with password: ', i.Password, ' from IP: ', CONNECTIONPROPERTY('client_net_address')),
            GETUTCDATE()
        FROM inserted i;
    END
END
GO

-- SECURITY VULNERABILITY: Creating log table without proper access controls
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'SystemLog') AND type in (N'U'))
BEGIN
    CREATE TABLE SystemLog (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Message NVARCHAR(MAX),
        CreatedAt DATETIME2 DEFAULT GETUTCDATE()
    );
END
GO

-- SECURITY VULNERABILITY: View that exposes all user data including passwords
CREATE OR ALTER VIEW vw_AllUserData
AS
SELECT 
    u.Id,
    u.Username,
    u.Password, -- SECURITY VULNERABILITY: Password in view
    u.Email,
    u.FirstName + ' ' + u.LastName AS FullName,
    u.Role,
    u.IsActive,
    u.CreatedAt,
    u.LastLoginAt,
    b.AccountNumber,
    b.RoutingNumber,
    b.Balance
FROM Users u
LEFT JOIN BankAccounts b ON u.Id = b.UserId;
GO

-- SECURITY VULNERABILITY: Granting public access to sensitive views and functions
GRANT SELECT ON vw_AllUserData TO PUBLIC;
GRANT EXECUTE ON GetUserByUsername TO PUBLIC;
GRANT SELECT ON dbo.GetUserPassword TO PUBLIC;
GO

PRINT 'Database initialization completed with intentional security vulnerabilities for training purposes';
