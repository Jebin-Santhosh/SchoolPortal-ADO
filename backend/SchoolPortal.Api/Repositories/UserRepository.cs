using Microsoft.Data.SqlClient;
using SchoolPortal.Api.Models;

namespace SchoolPortal.Api.Repositories;

public class UserRepository : IUserRepository
{
    private readonly string _cs;

    public UserRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("Default")!;

    public User? GetById(int id)
    {
        using var con = new SqlConnection(_cs);
        using var cmd = new SqlCommand(@"
            SELECT UserId, FullName, DateOfBirth, Designation, Email, PasswordHash, Status
            FROM Users
            WHERE UserId = @id", con);
        cmd.Parameters.AddWithValue("@id", id);
        con.Open();
        using var rd = cmd.ExecuteReader();
        if (!rd.Read()) return null;
        return new User
        {
            UserId = (int)rd["UserId"],
            FullName = (string)rd["FullName"],
            DateOfBirth = (DateTime)rd["DateOfBirth"],
            Designation = (string)rd["Designation"],
            Email = (string)rd["Email"],
            PasswordHash = (string)rd["PasswordHash"],
            Status = (string)rd["Status"]
        };
    }

    public User? GetByEmail(string email)
    {
        using var con = new SqlConnection(_cs);
        using var cmd = new SqlCommand(@"
            SELECT UserId, FullName, DateOfBirth, Designation, Email, PasswordHash, Status
            FROM Users
            WHERE Email = @em", con);
        cmd.Parameters.AddWithValue("@em", email);
        con.Open();
        using var rd = cmd.ExecuteReader();
        if (!rd.Read()) return null;
        return new User
        {
            UserId = (int)rd["UserId"],
            FullName = (string)rd["FullName"],
            DateOfBirth = (DateTime)rd["DateOfBirth"],
            Designation = (string)rd["Designation"],
            Email = (string)rd["Email"],
            PasswordHash = (string)rd["PasswordHash"],
            Status = (string)rd["Status"]
        };
    }

    public int Add(User u)
    {
        using var con = new SqlConnection(_cs);
        using var cmd = new SqlCommand(@"
            INSERT INTO Users (FullName, DateOfBirth, Designation, Email, PasswordHash, Status)
            OUTPUT INSERTED.UserId
            VALUES (@fn, @dob, @des, @em, @ph, @st)", con);
        cmd.Parameters.AddWithValue("@fn", u.FullName);
        cmd.Parameters.AddWithValue("@dob", u.DateOfBirth);
        cmd.Parameters.AddWithValue("@des", u.Designation);
        cmd.Parameters.AddWithValue("@em", u.Email);
        cmd.Parameters.AddWithValue("@ph", u.PasswordHash);
        cmd.Parameters.AddWithValue("@st", u.Status);
        con.Open();
        return (int)cmd.ExecuteScalar()!;
    }

    public bool AdminExists()
    {
        using var con = new SqlConnection(_cs);
        using var cmd = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Designation = 'Admin'", con);
        con.Open();
        return (int)cmd.ExecuteScalar()! > 0;
    }

    public List<PendingTeacher> GetPendingTeachers()
    {
        using var con = new SqlConnection(_cs);
        using var cmd = new SqlCommand(@"
            SELECT UserId, FullName, Email, DateOfBirth, CreatedAt
            FROM Users
            WHERE Designation = 'Teacher' AND Status = 'Pending'
            ORDER BY CreatedAt", con);
        con.Open();
        using var rd = cmd.ExecuteReader();
        var res = new List<PendingTeacher>();
        while (rd.Read())
            res.Add(new PendingTeacher
            {
                UserId = (int)rd["UserId"],
                FullName = (string)rd["FullName"],
                Email = (string)rd["Email"],
                DateOfBirth = (DateTime)rd["DateOfBirth"],
                CreatedAt = DateTime.SpecifyKind((DateTime)rd["CreatedAt"], DateTimeKind.Utc)
            });
        return res;
    }

    public bool SetTeacherStatus(int id, string status, int adminId)
    {
        using var con = new SqlConnection(_cs);
        using var cmd = new SqlCommand(@"
            UPDATE Users
            SET Status = @st, ReviewedBy = @by, ReviewedAt = SYSUTCDATETIME()
            WHERE UserId = @id AND Designation = 'Teacher' AND Status = 'Pending'", con);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.Parameters.AddWithValue("@st", status);
        cmd.Parameters.AddWithValue("@by", adminId);
        con.Open();
        return cmd.ExecuteNonQuery() > 0;
    }
}