USE SchoolDb;
GO

CREATE TABLE RefreshTokens (
    RefreshTokenId INT IDENTITY(1,1) PRIMARY KEY,
    UserId         INT NOT NULL CONSTRAINT FK_RefreshTokens_User REFERENCES Users(UserId),
    TokenHash      CHAR(64) NOT NULL CONSTRAINT UQ_RefreshTokens_Hash UNIQUE,
    ExpiresAt      DATETIME2 NOT NULL,
    CreatedAt      DATETIME2 NOT NULL CONSTRAINT DF_RefreshTokens_CreatedAt DEFAULT SYSUTCDATETIME(),
    RevokedAt      DATETIME2 NULL,
    ReplacedByHash CHAR(64) NULL
);

CREATE INDEX IX_RefreshTokens_UserId ON RefreshTokens(UserId);
GO