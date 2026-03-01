CREATE PROCEDURE [dbo].[SearchGarbageBin]
	@Keyword NVARCHAR(100)
AS
BEGIN
    SELECT *
    FROM GarbageBin
    WHERE BinName LIKE '%' + @Keyword + '%'
       OR Location LIKE '%' + @Keyword + '%'
END