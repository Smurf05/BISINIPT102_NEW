CREATE PROCEDURE [dbo].[GetResident]
    @ResidentId   INT           = NULL,
    @ResidentCode NVARCHAR(20)  = NULL
AS
BEGIN
    SET NOCOUNT ON;

    -- Fetch by ResidentId or ResidentCode. If both NULL, returns all.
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
    WHERE (@ResidentId IS NULL OR ResidentId = @ResidentId)
      AND (@ResidentCode IS NULL OR ResidentCode = @ResidentCode);
END
