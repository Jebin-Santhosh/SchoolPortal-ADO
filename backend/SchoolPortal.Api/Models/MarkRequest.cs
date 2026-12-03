namespace SchoolPortal.Api.Models;

public class MarkRequest
{
    public int StudentId { get; set; }
    public int SubjectId { get; set; }
    public int Score { get; set; }
    public int EnteredBy { get; set; }
}