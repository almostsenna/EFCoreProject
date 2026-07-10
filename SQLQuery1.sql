IF COL_LENGTH('dbo.Wizards', 'EnrollmentYear') IS NULL
BEGIN
    ALTER TABLE dbo.Wizards
    ADD EnrollmentYear INT NOT NULL DEFAULT 1991;
END;