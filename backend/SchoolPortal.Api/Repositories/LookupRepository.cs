using System.Data;
using Microsoft.Data.SqlClient;
using SchoolPortal.Api.Models;

namespace SchoolPortal.Api.Repositories;

public class LookupRepository : ILookupRepository
{
    private readonly string _cs;

    public LookupRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("Default")!;

    public List<Subject> GetSubjects()
    {
        using var da = new SqlDataAdapter("SELECT SubjectId, SubjectName FROM Subjects ORDER BY SubjectName", _cs);
        var dt = new DataTable();
        da.Fill(dt);
        var res = new List<Subject>();
        foreach (DataRow r in dt.Rows)
            res.Add(new Subject { SubjectId = (int)r["SubjectId"], SubjectName = (string)r["SubjectName"] });
        return res;
    }

    public List<StudentOption> GetStudents()
    {
        using var con = new SqlConnection(_cs);
        using var cmd = new SqlCommand("SELECT UserId, FullName FROM Users WHERE Designation = 'Student' ORDER BY FullName", con);
        con.Open();
        using var rd = cmd.ExecuteReader();
        var res = new List<StudentOption>();
        while (rd.Read())
            res.Add(new StudentOption { UserId = (int)rd["UserId"], FullName = (string)rd["FullName"] });
        return res;
    }
}