--Вывести список участиников, занявших когда-либо призовые места, и их лучший балл на соревновании
--Отсортировать по убыванию баллов, фамилии выводить в лексикографическом порядке
--Группировка, фильтрация, сортировка, правое соединение

SELECT Participants.FIO AS 'ФИО', max(Results.TotalPoints) AS 'Баллов'
FROM Results
JOIN Participants on Results.ParticipantID = Participants.ParticipantID
WHERE Results.PrizePlace = 1
GROUP BY Participants.FIO
ORDER BY max(Results.TotalPoints) DESC, Participants.FIO
go

--Вывести список зарегистрированных учатников, которые ни разу не принимали участия
--Фильтрация, левое соединение
SELECT Participants.FIO
FROM Participants
LEFT JOIN Results ON Participants.ParticipantID = Results.ParticipantID
WHERE Results.ParticipantID IS NULL;
go

--Вывести призёров с соревнования, проходившего в 2017 году
--пересечение
SELECT FIO from Participants
INTERSECT
SELECT Participants.FIO
FROM Participants
JOIN Results ON Participants.ParticipantID = Results.ParticipantID
JOIN Competitions ON Results.CompetitionID = Competitions.CompetitionID
WHERE YEAR(Competitions.CompetitionDate) = 2017;

--Изменить цвета трасс на желтый, если их протяженность от 2 до 2.5 км
UPDATE Trails
SET TrailDifficulty = 'желтый'
WHERE TrailDistance BETWEEN 2 AND 2.5
go

--Удалить трассы, которые ни разу не участвовали в зачете
DELETE FROM Trails
WHERE TrailID IN (SELECT Trails.TrailID
FROM Trails
LEFT JOIN Tracks ON Tracks.TrailID = Trails.TrailID
WHERE Tracks.TrackID IS NULL)
