CREATE TABLE IF NOT EXISTS Users (
    Id            INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
    Username      TEXT    NOT NULL,
    PasswordHash  TEXT    NOT NULL,
    PasswordSalt  TEXT    NOT NULL,
    CreatedAt     TEXT    NOT NULL
);

CREATE UNIQUE INDEX IF NOT EXISTS IX_Users_Username ON Users (Username);

CREATE TABLE IF NOT EXISTS Scans (
    Id              INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
    UserId          INTEGER NOT NULL,
    ImageFileName   TEXT    NOT NULL,
    TopLabel        TEXT    NOT NULL,
    TopConfidence   REAL    NOT NULL,
    InferenceMs     INTEGER NOT NULL,
    IsCorrect       INTEGER NULL,
    CorrectedLabel  TEXT    NULL,
    CreatedAt       TEXT    NOT NULL,
    CONSTRAINT FK_Scans_Users_UserId FOREIGN KEY (UserId) REFERENCES Users (Id) ON DELETE CASCADE
);

CREATE INDEX IF NOT EXISTS IX_Scans_UserId_CreatedAt ON Scans (UserId, CreatedAt);

CREATE TABLE IF NOT EXISTS ScanPredictions (
    Id          INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
    ScanId      INTEGER NOT NULL,
    Rank        INTEGER NOT NULL,
    ClassIndex  INTEGER NOT NULL,
    Label       TEXT    NOT NULL,
    Confidence  REAL    NOT NULL,
    CONSTRAINT FK_ScanPredictions_Scans_ScanId FOREIGN KEY (ScanId) REFERENCES Scans (Id) ON DELETE CASCADE
);

CREATE INDEX IF NOT EXISTS IX_ScanPredictions_ScanId ON ScanPredictions (ScanId);
