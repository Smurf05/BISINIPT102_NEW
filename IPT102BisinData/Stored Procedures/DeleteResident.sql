CREATE PROCEDURE [dbo].[DeleteResident]
    @ResidentId INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM [dbo].[Resident]
    WHERE ResidentId = @ResidentId;
END
