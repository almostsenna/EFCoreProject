CREATE VIEW vw_WizardWands
AS
SELECT
    w.Name AS WizardName,
    w.House,
    wand.CoreMaterial
FROM Wizards AS w
JOIN Wands AS wand
    ON w.WizardId = wand.WizardId;