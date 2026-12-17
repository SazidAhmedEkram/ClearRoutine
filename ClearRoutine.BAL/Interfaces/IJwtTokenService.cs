namespace ClearRoutine.BAL.Interfaces;

public interface IJwtTokenService
{
    string GenerateToken(Guid userId, string fullName, string email);
}