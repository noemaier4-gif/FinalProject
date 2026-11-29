SELECT * FROM Users WHERE Username = 'admin';

SELECT COUNT(*) FROM Users WHERE Username = 'noa';

SELECT * FROM Users ORDER BY Role, Username;

SELECT * FROM ContactMessages ORDER BY IsHandled, Id DESC;
