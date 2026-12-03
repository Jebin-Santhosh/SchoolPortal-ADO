using SchoolPortal.Api.Models;

namespace SchoolPortal.Api.Repositories;

public interface IUserRepository
{
    User? GetByEmail(string email);
    int Add(User u);
}