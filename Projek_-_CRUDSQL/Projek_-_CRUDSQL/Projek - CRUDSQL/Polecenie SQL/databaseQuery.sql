	Tworzenie tabeli 
CREATE TABLE Students
(
    StudentID int PRIMARY KEY  IDENTITY(1,1),
    StudentName varchar(50) NOT NULL,
    StudentAddress varchar(50) NOT NULL,
    StudentIndex varchar(50) NOT NULL
);

CREATE TABLE Subjects
(
    SubjectID int PRIMARY KEY IDENTITY(1,1),
    StudentID int FOREIGN KEY REFERENCES Students(StudentID),
    SubjectName varchar(50) NOT NULL,
    SubjectWeight int NOT NULL
);


-- procedura do dodawania studentów
GO
CREATE PROCEDURE sp_InsertStudent
    @StudentName varchar(50),
    @StudentAddress varchar(50),
    @StudentIndex varchar(50)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        INSERT INTO Students (StudentName, StudentAddress, StudentIndex)
        VALUES (@StudentName, @StudentAddress, @StudentIndex)
    END TRY
    BEGIN CATCH
        PRINT 'Nie uda³o siê dodaæ nowego studenta'
    END CATCH
END


-- procedura do usuwania studentów
GO
CREATE PROCEDURE sp_DeleteStudent
    @StudentID int
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        DELETE FROM Students WHERE StudentID = @StudentID
    END TRY
    BEGIN CATCH
        PRINT 'Nie uda³o siê usun¹æ Studenta'
    END CATCH
END

-- procedura do edycji danych studentów
GO
CREATE PROCEDURE sp_UpdateStudent
    @StudentID int,
    @StudentName varchar(50),
    @StudentAddress varchar(50),
    @StudentIndex varchar(50)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        UPDATE Students
        SET StudentName = @StudentName,
            StudentAddress = @StudentAddress,
            StudentIndex = @StudentIndex
        WHERE StudentID = @StudentID
    END TRY
    BEGIN CATCH
        PRINT 'Nie uda³o siê edytowaæ studenta'
    END CATCH
END

Select * from dbo.Students 

Select * from dbo.Subjects