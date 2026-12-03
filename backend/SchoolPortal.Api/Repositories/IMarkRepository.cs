using SchoolPortal.Api.Models;

namespace SchoolPortal.Api.Repositories;

public interface IMarkRepository
{
    List<Mark> GetAll();
    Mark? GetById(int id);
    int Add(MarkRequest m);
    bool Update(int id, MarkRequest m);
    bool Delete(int id);
}