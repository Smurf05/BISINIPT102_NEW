CREATE PROCEDURE [dbo].[DeleteResident]
   @Rid INT
AS
BEGIN
    SET NOCOUNT ON;
    
    DELETE FROM Resident WHERE Rid = @Rid
END