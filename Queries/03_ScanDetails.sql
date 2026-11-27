SELECT s.Id, s.TopLabel, s.TopConfidence, s.InferenceMs, s.IsCorrect, s.CorrectedLabel, s.CreatedAt,
       p.Rank, p.Label, p.Confidence
FROM Scans s
JOIN ScanPredictions p ON p.ScanId = s.Id
WHERE s.Id = 1 AND s.UserId = 1
ORDER BY p.Rank;
