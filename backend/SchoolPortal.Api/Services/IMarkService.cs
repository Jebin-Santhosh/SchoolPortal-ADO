using SchoolPortal.Api.Models;

namespace SchoolPortal.Api.Services;

public interface IMarkService
{
    List<Mark> GetAll();
    Mark? GetById(int id);
    int Add(MarkRequest m);
    bool Update(int id, MarkRequest m);
    bool Delete(int id);
}