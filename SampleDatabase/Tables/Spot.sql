CREATE TABLE [dbo].[Spot]
(
	[Id] INT NOT NULL IDENTITY,
	[Longitude] DECIMAL(9,6) NOT NULL,
	[Latitude] DECIMAL(9,6) NOT NULL,
    CONSTRAINT [PK_Spot] PRIMARY KEY ([Id]),
	CONSTRAINT [UK_Spot_Coord] UNIQUE (Longitude, Latitude)
)
