CREATE DATABASE SchoolDb;
GO
USE SchoolDb;
GO

CREATE TABLE Users (
    UserId        INT IDENTITY(1,1) PRIMARY KEY,
    FullName      NVARCHAR(100) NOT NULL,
    DateOfBirth   DATE          NOT NULL,
    Designation   NVARCHAR(10)  NOT NULL CONSTRAINT CK_Users_Designation CHECK (Designation IN ('Teacher', 'Student')),
    Email         NVARCHAR(150) NOT NULL CONSTRAINT UQ_Users_Email UNIQUE,
    PasswordHash  NVARCHAR(255) NOT NULL,
    CreatedAt     DATETIME2     NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT SYSUTCDATETIME()
);

CREATE TABLE Subjects (
    SubjectId    INT IDENTITY(1,1) PRIMARY KEY,
    SubjectName  NVARCHAR(50) NOT NULL CONSTRAINT UQ_Subjects_Name UNIQUE
);

CREATE TABLE Marks (
    MarkId     INT IDENTITY(1,1) PRIMARY KEY,
    StudentId  INT NOT NULL CONSTRAINT FK_Marks_Student   REFERENCES Users(UserId),
    SubjectId  INT NOT NULL CONSTRAINT FK_Marks_Subject   REFERENCES Subjects(SubjectId),
    Score      INT NOT NULL CONSTRAINT CK_Marks_Score     CHECK (Score BETWEEN 0 AND 100),
    EnteredBy  INT NOT NULL CONSTRAINT FK_Marks_EnteredBy REFERENCES Users(UserId),
    UpdatedAt  DATETIME2 NOT NULL CONSTRAINT DF_Marks_UpdatedAt DEFAULT SYSUTCDATETIME(),
    CONSTRAINT UQ_Marks_StudentSubject UNIQUE (StudentId, SubjectId)
);

INSERT INTO Subjects (SubjectName)
VALUES ('Mathematics'), ('Physics'), ('Chemistry'), ('English'), ('Computer Science');
GO
