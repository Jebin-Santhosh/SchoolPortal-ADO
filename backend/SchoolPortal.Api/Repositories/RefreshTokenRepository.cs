using Microsoft.Data.SqlClient;
using SchoolPortal.Api.Models;

namespace SchoolPortal.Api.Repositories;

public class RefreshTokenRepository : IRefreshTokenRepository
{
    private readonly string _cs;

    public RefreshTokenRepository(IConfiguration cfg) => _cs = cfg.GetConnectionString("Default")!;

    public void Add(int userId, string tokenHash, DateTime expiresAt)
    {
        using var con = new SqlConnection(_cs);
        using var cmd = new SqlCommand(@"
            INSERT INTO RefreshTokens (UserId, TokenHash, ExpiresAt)
            VALUES (@uid, @h, @exp)", con);
        cmd.Parameters.AddWithValue("@uid", userId);
        cmd.Parameters.AddWithValue("@h", tokenHash);
        cmd.Parameters.AddWithValue("@exp", expiresAt);
        con.Open();
        cmd.ExecuteNonQuery();
    }

    public RefreshToken? GetByHash(string tokenHash)
    {
        using var con = new SqlConnection(_cs);
        using var cmd = new SqlCommand(@"
            SELECT UserId, TokenHash, ExpiresAt, RevokedAt
            FROM RefreshTokens
            WHERE TokenHash = @h", con);
        cmd.Parameters.AddWithValue("@h", tokenHash);
        con.Open();
        using var rd = cmd.ExecuteReader();
        if (!rd.Read()) return null;
        return new RefreshToken
        {
            UserId = (int)rd["UserId"],
            TokenHash = (string)rd["TokenHash"],
            ExpiresAt = (DateTime)rd["ExpiresAt"],
            RevokedAt = rd["RevokedAt"] == DBNull.Value ? null : (DateTime)rd["RevokedAt"]
        };
    }

    public void Revoke(string tokenHash, string? replacedByHash)
    {
        using var con = new SqlConnection(_cs);
        using var cmd = new SqlCommand(@"
            UPDATE RefreshTokens
            SET RevokedAt = SYSUTCDATETIME(), ReplacedByHash = @rep
            WHERE TokenHash = @h AND RevokedAt IS NULL", con);
        cmd.Parameters.AddWithValue("@h", tokenHash);
        cmd.Parameters.AddWithValue("@rep", (object?)replacedByHash ?? DBNull.Value);
        con.Open();
        cmd.ExecuteNonQuery();
    }

    public void RevokeAllForUser(int userId)
    {
        using var con = new SqlConnection(_cs);
        using var cmd = new SqlCommand(@"
            UPDATE RefreshTokens
            SET RevokedAt = SYSUTCDATETIME()
            WHERE UserId = @uid AND RevokedAt IS NULL", con);
        cmd.Parameters.AddWithValue("@uid", userId);
        con.Open();
        cmd.ExecuteNonQuery();
    }
}