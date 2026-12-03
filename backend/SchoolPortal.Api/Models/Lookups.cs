namespace SchoolPortal.Api.Models;

public class Subject
{
    public int SubjectId { get; set; }
    public string SubjectName { get; set; } = "";
}

public class StudentOption
{
    public int UserId { get; set; }
    public string FullName { get; set; } = "";
}