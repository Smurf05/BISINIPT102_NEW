CREATE TABLE [dbo].[Resident]
(
	 ResidentId INT IDENTITY(1,1) PRIMARY KEY,
    ResidentCode NVARCHAR(20) UNIQUE,
    FirstName NVARCHAR(50),
    LastName NVARCHAR(50),
    MiddleName NVARCHAR(50),
    Gender NVARCHAR(10),
    DateOfBirth DATE,
    CivilStatus NVARCHAR(20),
)
