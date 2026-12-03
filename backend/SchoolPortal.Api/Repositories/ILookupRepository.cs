using SchoolPortal.Api.Models;

namespace SchoolPortal.Api.Repositories;

public interface ILookupRepository
{
    List<Subject> GetSubjects();
    List<StudentOption> GetStudents();
}