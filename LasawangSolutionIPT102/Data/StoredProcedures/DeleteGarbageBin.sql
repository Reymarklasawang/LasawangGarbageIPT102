CREATE PROCEDURE [dbo].[DeleteGarbageBin]
	@BinId INT
AS
BEGIN
    DELETE FROM GarbageBin
    WHERE BinId = @BinId
END