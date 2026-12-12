DELETE FROM Predictions WHERE ScanId = 1;
DELETE FROM Scans WHERE Id = 1;

DELETE FROM Predictions WHERE ScanId IN (SELECT Id FROM Scans WHERE UserId = 2);
DELETE FROM Scans WHERE UserId = 2;
DELETE FROM Users WHERE Id = 2;

DELETE FROM ContactMessages WHERE Id = 1;
