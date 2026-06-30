CREATE TABLE Participants(
	ParticipantID INT PRIMARY KEY IDENTITY(1,1),
	FIO NVARCHAR(100) NOT NULL,
	Email VARCHAR(30) NOT NULL UNIQUE,
	DateOfBirth DATE CHECK (DateOfBirth > '01.01.1940' AND DateOFBirth < '31.12.2100'),
	EmailLower AS LOWER(Email) PERSISTED 
);
CREATE INDEX IX_Participants_EmailLower ON Participants(EmailLower);

CREATE TABLE Memberships(
	MembershipID INT PRIMARY KEY IDENTITY(1,1),
	ParticipantsCount INT NOT NULL CHECK(ParticipantsCount > 0);
);


CREATE TABLE Groups(
	GroupID INT PRIMARY KEY IDENTITY(1,1),
	ParticipantID INT FOREIGN KEY REFERENCES Participants(ParticipantID),
	MembershipID INT FOREIGN KEY REFERENCES Memberships(MembershipID)
);

CREATE TABLE Trails(
	TrailID INT PRIMARY KEY IDENTITY(1,1),
	TrailDistance REAL NOT NULL,
	TrailDifficulty NVARCHAR(7) CHECK (TrailDifficulty in ('красный', 'желтый', 'зеленый'))
);

CREATE TABLE Races(
	RaceID INT PRIMARY KEY IDENTITY(1,1),
	RaceTrailsCount INT NOT NULL CHECK(RaceTrailsCount > 0)	
);

CREATE TABLE Tracks(
	TrackID INT PRIMARY KEY IDENTITY(1,1),
	RaceID INT FOREIGN KEY REFERENCES Races(RaceID),
	TrailID INT FOREIGN KEY REFERENCES Trails(TrailID)
);

CREATE TABLE Competitions(
	CompetitionID UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
	GroupID INT FOREIGN KEY REFERENCES Groups(GroupID),
	TrackID INT FOREIGN KEY REFERENCES Tracks(TrackID),
	CompetitionDate DATE NOT NULL CHECK (CompetitionDate > '01.01.1980' AND CompetitionDate < '31.12.2100')
);

CREATE TABLE Results(
	ParticipantID INT FOREIGN KEY REFERENCES Participants(ParticipantID),
	CompetitionID UNIQUEIDENTIFIER FOREIGN KEY REFERENCES Competitions(CompetitionID),
	TotalTime TIME NOT NULL DEFAULT '0:00',
	TotalPoints INT NOT NULL DEFAULT 0,
	PrizePlace BIT NOT NULL DEFAULT 0
);
go

INSERT INTO Participants(FIO, DateOfBirth, Email)
 VALUES ('Иванов Иван Иванович', '12.12.2000', 'cuxekih_epu67@aol.com'),   --1
 ('Иванова Мария Давидовна', '27.05.1999', 'kava_renufa66@hotmail.com'),   --2
 ('Шаповалов Леонид Ярославович', '30.01.2010', 'seveze_sobe43@aol.com'),  --3
 ('Соболев Макар Михайлович', '16.11.2003', 'dag-iwokaku1@yandex.ru'),     --4
 ('Денисова Мария Дмитриевна', '01.04.2001', 'mocafev-uva71@list.ru'),     --5
 ('Михайлова Анна Степановна', '19.03.2005', 'bositub-eke80@hotmail.com'); --6
 go


 INSERT INTO Memberships(ParticipantsCount)
 VALUES (3),
 (4),
 (5);
 go

 INSERT INTO Groups(MembershipID, ParticipantID)
 VALUES 
 (1, 1),
 (1, 2),
 (1, 5),
 (2, 1),
 (2, 3),
 (2, 6),
 (2, 5),
 (3, 1),
 (3, 2),
 (3, 3),
 (3, 5),
 (3, 6);
 go


 INSERT INTO Trails(TrailDistance, TrailDifficulty)
 VALUES (1.3, 'зеленый'), --1
 (2.0, 'желтый'), --        2
 (1.7, 'красный'), --       3
 (4.1, 'зеленый'), --       4
 (2.6, 'красный'), --       5
 (2.9, 'желтый'); --        6
 go

 INSERT INTO Races(RaceTrailsCount)
 VALUES (3),
 (2),
 (2);
 go

 INSERT INTO Tracks(RaceID, TrailID)
 VALUES (1, 1),
 (1, 4),
 (1, 2),
(2, 3),
(2, 5),
(3, 1),
(3, 4);
go

INSERT INTO Competitions(GroupID, TrackID, CompetitionDate)
VALUES (1, 1, '14.02.2016'),
(4, 1, '17.01.2017'),
(8, 1, '01.02.2018');


INSERT INTO Results (ParticipantID, CompetitionID, TotalTime, TotalPoints, PrizePlace)
VALUES 
(1, (SELECT CompetitionID
FROM Competitions
WHERE CompetitionDate = '14.02.2016'), '5:20', 63, 0),

(1, (SELECT CompetitionID
FROM Competitions
WHERE CompetitionDate = '17.01.2017'), '15:02', 14, 0),

(1, (SELECT CompetitionID
FROM Competitions
WHERE CompetitionDate = '01.02.2018'), '3:36', 70, 1),

(2, (SELECT CompetitionID
FROM Competitions
WHERE CompetitionDate = '14.02.2016'), '4:35', 64, 1),

(2, (SELECT CompetitionID
FROM Competitions
WHERE CompetitionDate = '01.02.2018'), '3:37', 68, 1),

(3, (SELECT CompetitionID
FROM Competitions
WHERE CompetitionDate = '17.01.2017'), '10:31', 20, 0),

(3, (SELECT CompetitionID
FROM Competitions
WHERE CompetitionDate = '01.02.2018'), '4:56', 57, 1),

(5, (SELECT CompetitionID
FROM Competitions
WHERE CompetitionDate = '14.02.2016'), '3:59', 70, 1),

(5, (SELECT CompetitionID
FROM Competitions
WHERE CompetitionDate = '17.01.2017'), '13:31', 17, 0),

(5, (SELECT CompetitionID
FROM Competitions
WHERE CompetitionDate = '01.02.2018'), '6:02', 54, 0),

(6, (SELECT CompetitionID
FROM Competitions
WHERE CompetitionDate = '17.01.2017'), '9:51', 30, 1),

(6, (SELECT CompetitionID
FROM Competitions
WHERE CompetitionDate = '01.02.2018'), '7:46', 40, 0);
go

