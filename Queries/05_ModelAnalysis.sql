SELECT p.Rank, COUNT(*) AS Times
FROM Scans s
JOIN ScanPredictions p ON p.ScanId = s.Id
WHERE s.IsCorrect = 0
  AND s.CorrectedLabel IS NOT NULL
  AND LOWER(p.Label) = LOWER(s.CorrectedLabel)
GROUP BY p.Rank
ORDER BY p.Rank;

SELECT CASE
           WHEN TopConfidence >= 0.7 THEN 'high'
           WHEN TopConfidence >= 0.3 THEN 'medium'
           ELSE 'low'
       END AS ConfidenceLevel,
       COUNT(*) AS Scans,
       SUM(CASE WHEN IsCorrect = 1 THEN 1 ELSE 0 END) AS Correct,
       SUM(CASE WHEN IsCorrect = 0 THEN 1 ELSE 0 END) AS Wrong
FROM Scans
GROUP BY ConfidenceLevel;
