-- 1. Create the table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Resident')
BEGIN
    CREATE TABLE [dbo].[Resident]
    (
        [Rid] INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
        Code NVARCHAR(50) NOT NULL UNIQUE,
        FirstName NVARCHAR(100) NOT NULL,
        LastName NVARCHAR(100) NOT NULL,
        MiddleName NVARCHAR(100) NULL,
        Gender NVARCHAR(10) NOT NULL,
        DateOfBirth DATE NOT NULL,
        CivilStatus NVARCHAR(20) NOT NULL
    )
END;
GO

-- 2. Create or update GetResident
CREATE OR ALTER PROCEDURE [dbo].[GetResident]
    @Rid INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT Rid, Code, FirstName, LastName, MiddleName, Gender, DateOfBirth, CivilStatus
    FROM Resident
    WHERE (@Rid IS NULL OR Rid = @Rid)
    ORDER BY LastName, FirstName;
END;
GO

-- 3. Create or update CreateResident
CREATE OR ALTER PROCEDURE [dbo].[CreateResident]
    @Code NVARCHAR(50),
    @FirstName NVARCHAR(100),
    @LastName NVARCHAR(100),
    @MiddleName NVARCHAR(100) = NULL,
    @Gender NVARCHAR(10),
    @DateOfBirth DATE,
    @CivilStatus NVARCHAR(20),
    @NewRid INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    INSERT INTO Resident (Code, FirstName, LastName, MiddleName, Gender, DateOfBirth, CivilStatus)
    VALUES (@Code, @FirstName, @LastName, @MiddleName, @Gender, @DateOfBirth, @CivilStatus)
    
    SET @NewRid = SCOPE_IDENTITY()
END;
GO

-- 4. Create or update UpdateResident
CREATE OR ALTER PROCEDURE [dbo].[UpdateResident]
    @Rid INT,
    @Code NVARCHAR(50),
    @FirstName NVARCHAR(100),
    @LastName NVARCHAR(100),
    @MiddleName NVARCHAR(100) = NULL,
    @Gender NVARCHAR(10),
    @DateOfBirth DATE,
    @CivilStatus NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE Resident
    SET Code = @Code,
        FirstName = @FirstName,
        LastName = @LastName,
        MiddleName = @MiddleName,
        Gender = @Gender,
        DateOfBirth = @DateOfBirth,
        CivilStatus = @CivilStatus
    WHERE Rid = @Rid
END;
GO

-- 5. Create or update DeleteResident
CREATE OR ALTER PROCEDURE [dbo].[DeleteResident]
   @Rid INT
AS
BEGIN
    SET NOCOUNT ON;
    
    DELETE FROM Resident WHERE Rid = @Rid
END;
GO