CREATE PROCEDURE GetResident
    @Rid INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT Rid, Code, FirstName, LastName, MiddleName, Gender, DateOfBirth, CivilStatus
    FROM Resident
    WHERE (@Rid IS NULL OR Rid = @Rid)
    ORDER BY LastName, FirstName;
END;