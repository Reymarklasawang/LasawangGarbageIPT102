CREATE TABLE [dbo].[GarbageBin]
(
    BinId INT IDENTITY(1,1) PRIMARY KEY,

    BinName NVARCHAR(100) NOT NULL,
    Location NVARCHAR(150) NOT NULL,

    FillLevel NVARCHAR(50),
    Status NVARCHAR(50),

    LastCollected DATETIME
);