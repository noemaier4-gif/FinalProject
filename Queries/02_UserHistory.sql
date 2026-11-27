SELECT s.Id, s.TopLabel, s.TopConfidence, s.IsCorrect, s.CreatedAt
FROM Scans s
JOIN Users u ON u.Id = s.UserId
WHERE u.Username = 'demo'
ORDER BY s.CreatedAt DESC;

SELECT s.Id, s.TopLabel, s.TopConfidence, s.CorrectedLabel, s.CreatedAt
FROM Scans s
WHERE s.UserId = 1
  AND (LOWER(s.TopLabel) LIKE '%dog%' OR LOWER(IFNULL(s.CorrectedLabel, '')) LIKE '%dog%')
ORDER BY s.CreatedAt DESC;
