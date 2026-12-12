UPDATE Users SET FullName = 'נועה לוי', Email = 'noa.levi@gmail.com' WHERE Id = 2;

UPDATE Users SET PasswordHash = 'NEW_HASH' WHERE Id = 2;

UPDATE Users SET Role = 'Admin' WHERE Id = 2;

UPDATE Users SET IsLocked = 1 WHERE Id = 2;

UPDATE Scans SET IsCorrect = 0, CorrectLabel = 'labrador' WHERE Id = 1;

UPDATE ContactMessages SET IsHandled = 1 WHERE Id = 1;
