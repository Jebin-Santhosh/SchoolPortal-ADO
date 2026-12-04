using SchoolPortal.Api.Models;

namespace SchoolPortal.Api.Repositories;

public interface IUserRepository
{
    User? GetById(int id);
    User? GetByEmail(string email);

    int Add(User u);
    bool AdminExists();
    List<PendingTeacher> GetPendingTeachers();
    bool SetTeacherStatus(int id, string status, int adminId);
}