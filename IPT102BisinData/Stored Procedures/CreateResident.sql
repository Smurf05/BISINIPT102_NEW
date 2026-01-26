CREATE PROCEDURE [dbo].[CreateResident]
    @ResidentCode NVARCHAR(20),
    @FirstName    NVARCHAR(50),
    @LastName     NVARCHAR(50),
    @MiddleName   NVARCHAR(50),
    @Gender       NVARCHAR(10),
    @DateOfBirth  DATE,
    @CivilStatus  NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO [dbo].[Resident]
        (ResidentCode, FirstName, LastName, MiddleName, Gender, DateOfBirth, CivilStatus)
    VALUES
        (@ResidentCode, @FirstName, @LastName, @MiddleName, @Gender, @DateOfBirth, @CivilStatus);

    SELECT 
        ResidentId,
        ResidentCode,
        FirstName,
        LastName,
        MiddleName,
        Gender,
        DateOfBirth,
        CivilStatus
    FROM [dbo].[Resident]
    WHERE ResidentId = SCOPE_IDENTITY();
END
