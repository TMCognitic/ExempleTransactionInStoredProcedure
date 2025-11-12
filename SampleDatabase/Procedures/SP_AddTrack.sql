CREATE PROCEDURE [dbo].[SP_AddTrack]
	@Name NVARCHAR(50),
	@Spots T_Coord READONLY
AS
BEGIN
	
	BEGIN TRANSACTION TR_AddTrack
	
	BEGIN TRY
		DECLARE @SpotIds TABLE (Id INT);		
		DECLARE @TrackId INT;

		--Insertion dans Spot des spots qui n'existe pas
		INSERT INTO Spot (Longitude, Latitude)
		SELECT DISTINCT Longitude, Latitude
		FROM @Spots AS S
		WHERE NOT EXISTS (SELECT * FROM Spot WHERE Longitude = S.Longitude AND Latitude = S.Latitude);

		--Récupération des Id de spot
		INSERT INTO @SpotIds (Id)
		SELECT Id
		FROM Spot AS TS
		JOIN @Spots AS VS ON TS.Longitude = VS.Longitude AND TS.Latitude = VS.Latitude;

		--Insertion du Track
		INSERT INTO Track (Name)
		VALUES (@Name);

		--Récupération du Track Id
		SET @TrackId = SCOPE_IDENTITY();

		--Insertion des Spots lié au Track
		INSERT INTO TrackSpot(TrackId, SpotId)
		SELECT @TrackId, Id
		FROM @SpotIds;

		COMMIT TRANSACTION TR_AddTrack
	END TRY
	BEGIN CATCH
		ROLLBACK TRANSACTION TR_AddTrack;		
		THROW;
	END CATCH


END
