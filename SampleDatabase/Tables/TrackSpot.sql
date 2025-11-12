CREATE TABLE [dbo].[TrackSpot]
(
	[Id] INT IDENTITY,
	[TrackId] INT NOT NULL,
	[SpotId] INT NOT NULL, 
    CONSTRAINT [PK_TrackSpot] PRIMARY KEY ([Id]),
	CONSTRAINT [FK_TrackSpot_Track] FOREIGN KEY ([TrackId]) REFERENCES [Track]([Id]),
	CONSTRAINT [FK_TrackSpot_Spot] FOREIGN KEY ([SpotId]) REFERENCES [Spot]([Id])
)
