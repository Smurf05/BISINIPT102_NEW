CREATE PROCEDURE [dbo].[CreateResident]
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
END