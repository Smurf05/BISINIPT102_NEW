CREATE PROCEDURE [dbo].[UpdateResident]
    @ResidentId   INT,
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

    UPDATE [dbo].[Resident]
    SET
        ResidentCode = @ResidentCode,
        FirstName    = @FirstName,
        LastName     = @LastName,
        MiddleName   = @MiddleName,
        Gender       = @Gender,
        DateOfBirth  = @DateOfBirth,
        CivilStatus  = @CivilStatus
    WHERE ResidentId = @ResidentId;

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
    WHERE ResidentId = @ResidentId;
END
