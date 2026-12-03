USE SchoolDb;
GO

ALTER TABLE Users DROP CONSTRAINT CK_Users_Designation;
ALTER TABLE Users ADD CONSTRAINT CK_Users_Designation CHECK (Designation IN ('Admin', 'Teacher', 'Student'));
GO

ALTER TABLE Users ADD
    Status     NVARCHAR(10) NOT NULL CONSTRAINT DF_Users_Status DEFAULT 'Approved',
    ReviewedBy INT NULL CONSTRAINT FK_Users_ReviewedBy REFERENCES Users(UserId),
    ReviewedAt DATETIME2 NULL;
GO

ALTER TABLE Users ADD CONSTRAINT CK_Users_Status CHECK (Status IN ('Pending', 'Approved', 'Rejected'));
GO

SELECT UserId, FullName, Designation, Status FROM Users;