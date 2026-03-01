CREATE PROCEDURE [dbo].[UpdateGarbageBin]
	(
    @BinId INT,
    @BinName NVARCHAR(100),
    @Location NVARCHAR(150),
    @FillLevel NVARCHAR(50),
    @Status NVARCHAR(50),
    @LastCollected DATETIME
)
AS
BEGIN
    UPDATE GarbageBin
    SET
        BinName = @BinName,
        Location = @Location,
        FillLevel = @FillLevel,
        Status = @Status,
        LastCollected = @LastCollected
    WHERE BinId = @BinId
END
