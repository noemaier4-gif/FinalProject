INSERT INTO Users (FullName, Username, Email, PasswordHash, Role, IsLocked, CreatedAt)
VALUES ('נועה כהן', 'noa', 'noa@gmail.com', 'HASH', 'User', 0, '2026-12-03 10:00:00');

INSERT INTO Scans (UserId, ImagePath, TopLabel, TopScore, IsCorrect, CorrectLabel, CreatedAt)
VALUES (2, 'photo_1.jpg', 'golden retriever', 0.82, NULL, NULL, '2026-12-03 10:05:00');

INSERT INTO Predictions (ScanId, Rank, Label, Score) VALUES (1, 1, 'golden retriever', 0.82);
INSERT INTO Predictions (ScanId, Rank, Label, Score) VALUES (1, 2, 'labrador retriever', 0.11);
INSERT INTO Predictions (ScanId, Rank, Label, Score) VALUES (1, 3, 'kuvasz', 0.03);

INSERT INTO ContactMessages (Name, Email, Subject, Message, IsHandled, CreatedAt)
VALUES ('נועה כהן', 'noa@gmail.com', 'שאלה', 'איך מוחקים זיהוי מההיסטוריה?', 0, '2026-12-03 10:10:00');
