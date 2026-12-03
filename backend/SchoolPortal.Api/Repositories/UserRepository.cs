using Microsoft.Data.SqlClient;
using SchoolPortal.Api.Models;

namespace SchoolPortal.Api.Repositories;

public class UserRepository : IUserRepository
{
    private readonly string _cs;

    public UserRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("Default")!;

    public User? GetByEmail(string email)
    {
        using var con = new SqlConnection(_cs);
        using var cmd = new SqlCommand(@"
            SELECT UserId, FullName, DateOfBirth, Designation, Email, PasswordHash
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
            PasswordHash = (string)rd["PasswordHash"]
        };
    }

    public int Add(User u)
    {
        using var con = new SqlConnection(_cs);
        using var cmd = new SqlCommand(@"
            INSERT INTO Users (FullName, DateOfBirth, Designation, Email, PasswordHash)
            OUTPUT INSERTED.UserId
            VALUES (@fn, @dob, @des, @em, @ph)", con);
        cmd.Parameters.AddWithValue("@fn", u.FullName);
        cmd.Parameters.AddWithValue("@dob", u.DateOfBirth);
        cmd.Parameters.AddWithValue("@des", u.Designation);
        cmd.Parameters.AddWithValue("@em", u.Email);
        cmd.Parameters.AddWithValue("@ph", u.PasswordHash);
        con.Open();
        return (int)cmd.ExecuteScalar()!;
    }
}