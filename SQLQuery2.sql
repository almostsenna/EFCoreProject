USE HogwartsMigrationsDB;
GO

CREATE OR ALTER PROCEDURE dbo.sp_GetWizardsByHouse
    @House NVARCHAR(20)
AS
BEGIN
    SELECT
        WizardId,
        Name,
        House,
        BloodStatus,
        YearEnrolled
    FROM dbo.Wizards
    WHERE House = @House;
END;
GO