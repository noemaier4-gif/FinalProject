SELECT * FROM Users WHERE Username = 'admin';

SELECT * FROM Users ORDER BY Role, Username;

SELECT * FROM Scans WHERE UserId = 2 ORDER BY CreatedAt DESC;

SELECT * FROM Predictions WHERE ScanId = 1 ORDER BY Rank;

SELECT u.FullName, s.TopLabel, s.TopScore, s.CreatedAt
FROM Scans s
JOIN Users u ON u.Id = s.UserId
ORDER BY s.CreatedAt DESC;

SELECT COUNT(*) AS TotalScans,
       SUM(CASE WHEN IsCorrect = 1 THEN 1 ELSE 0 END) AS CorrectScans,
       SUM(CASE WHEN IsCorrect = 0 THEN 1 ELSE 0 END) AS WrongScans,
       AVG(TopScore) AS AverageScore
FROM Scans
WHERE UserId = 2;

SELECT * FROM ContactMessages ORDER BY IsHandled, Id DESC;
