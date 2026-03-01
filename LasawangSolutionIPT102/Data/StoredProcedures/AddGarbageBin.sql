CREATE PROCEDURE [dbo].[AddGarbageBin]
	(
    @BinName NVARCHAR(100),
    @Location NVARCHAR(150),
    @FillLevel NVARCHAR(50),
    @Status NVARCHAR(50),
    @LastCollected DATETIME
)
AS
BEGIN
    INSERT INTO GarbageBin
    (
        BinName,
        Location,
        FillLevel,
        Status,
        LastCollected
    )
    VALUES
    (
        @BinName,
        @Location,
        @FillLevel,
        @Status,
        @LastCollected
    )
END