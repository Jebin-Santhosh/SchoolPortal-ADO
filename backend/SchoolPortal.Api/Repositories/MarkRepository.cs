using Microsoft.Data.SqlClient;
using SchoolPortal.Api.Models;

namespace SchoolPortal.Api.Repositories;

public class MarkRepository : IMarkRepository
{
    private readonly string _cs;

    public MarkRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("Default")!;

    private const string SelectSql = @"
        SELECT mark.MarkId, mark.StudentId, student.FullName AS StudentName,
               mark.SubjectId, subject.SubjectName, mark.Score, mark.EnteredBy, mark.UpdatedAt
        FROM Marks AS mark
        INNER JOIN Users    AS student ON student.UserId    = mark.StudentId
        INNER JOIN Subjects AS subject ON subject.SubjectId = mark.SubjectId";

    public List<Mark> GetAll()
    {
        var res = new List<Mark>();
        using var con = new SqlConnection(_cs);
        using var cmd = new SqlCommand(SelectSql + " ORDER BY mark.MarkId", con);
        con.Open();
        using var rd = cmd.ExecuteReader();
        while (rd.Read()) res.Add(Map(rd));
        return res;
    }

    public Mark? GetById(int id)
    {
        using var con = new SqlConnection(_cs);
        using var cmd = new SqlCommand(SelectSql + " WHERE mark.MarkId = @id", con);
        cmd.Parameters.AddWithValue("@id", id);
        con.Open();
        using var rd = cmd.ExecuteReader();
        return rd.Read() ? Map(rd) : null;
    }

    public int Add(MarkRequest m)
    {
        using var con = new SqlConnection(_cs);
        using var cmd = new SqlCommand(@"
            INSERT INTO Marks (StudentId, SubjectId, Score, EnteredBy)
            OUTPUT INSERTED.MarkId
            VALUES (@st, @sub, @sc, @by)", con);
        cmd.Parameters.AddWithValue("@st", m.StudentId);
        cmd.Parameters.AddWithValue("@sub", m.SubjectId);
        cmd.Parameters.AddWithValue("@sc", m.Score);
        cmd.Parameters.AddWithValue("@by", m.EnteredBy);
        con.Open();
        return (int)cmd.ExecuteScalar()!;
    }

    public bool Update(int id, MarkRequest m)
    {
        using var con = new SqlConnection(_cs);
        using var cmd = new SqlCommand(@"
            UPDATE Marks
            SET StudentId = @st, SubjectId = @sub, Score = @sc, EnteredBy = @by, UpdatedAt = SYSUTCDATETIME()
            WHERE MarkId = @id", con);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.Parameters.AddWithValue("@st", m.StudentId);
        cmd.Parameters.AddWithValue("@sub", m.SubjectId);
        cmd.Parameters.AddWithValue("@sc", m.Score);
        cmd.Parameters.AddWithValue("@by", m.EnteredBy);
        con.Open();
        return cmd.ExecuteNonQuery() > 0;
    }

    public bool Delete(int id)
    {
        using var con = new SqlConnection(_cs);
        using var cmd = new SqlCommand("DELETE FROM Marks WHERE MarkId = @id", con);
        cmd.Parameters.AddWithValue("@id", id);
        con.Open();
        return cmd.ExecuteNonQuery() > 0;
    }

    private static Mark Map(SqlDataReader rd) => new()
    {
        MarkId = (int)rd["MarkId"],
        StudentId = (int)rd["StudentId"],
        StudentName = (string)rd["StudentName"],
        SubjectId = (int)rd["SubjectId"],
        SubjectName = (string)rd["SubjectName"],
        Score = (int)rd["Score"],
        EnteredBy = (int)rd["EnteredBy"],
        UpdatedAt = DateTime.SpecifyKind((DateTime)rd["UpdatedAt"], DateTimeKind.Utc)
    };
}