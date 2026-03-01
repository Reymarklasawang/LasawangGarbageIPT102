CREATE PROCEDURE [dbo].[GetAllGarbageBin]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        BinId,
        BinName,
        Location,
        FillLevel,
        Status,
        LastCollected
    FROM dbo.GarbageBin
    ORDER BY BinId DESC;
END;