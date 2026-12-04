using SchoolPortal.Api.Models;

namespace SchoolPortal.Api.Repositories;

public interface IRefreshTokenRepository
{
    void Add(int userId, string tokenHash, DateTime expiresAt);
    RefreshToken? GetByHash(string tokenHash);
    void Revoke(string tokenHash, string? replacedByHash);
    void RevokeAllForUser(int userId);
}