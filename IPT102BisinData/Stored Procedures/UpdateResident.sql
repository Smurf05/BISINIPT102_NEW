CREATE PROCEDURE [dbo].[UpdateResident]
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
END