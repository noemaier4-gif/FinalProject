SELECT COUNT(*)                                           AS TotalScans,
       SUM(CASE WHEN IsCorrect IS NOT NULL THEN 1 ELSE 0 END) AS ScansWithFeedback,
       SUM(CASE WHEN IsCorrect = 1 THEN 1 ELSE 0 END)         AS CorrectScans,
       ROUND(AVG(TopConfidence), 4)                           AS AverageConfidence
FROM Scans
WHERE UserId = 1;

SELECT TopLabel, COUNT(*) AS Times
FROM Scans
WHERE UserId = 1
GROUP BY TopLabel
ORDER BY Times DESC
LIMIT 5;

SELECT ROUND(1.0 * SUM(CASE WHEN IsCorrect = 1 THEN 1 ELSE 0 END)
       / NULLIF(SUM(CASE WHEN IsCorrect IS NOT NULL THEN 1 ELSE 0 END), 0), 4) AS Accuracy
FROM Scans
WHERE UserId = 1;
