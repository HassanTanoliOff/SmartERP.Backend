namespace Application.Interfaces;

public interface ITokenGenerator
{
    string CreateAccessToken(int userId, string role);
    string GenerateRefreshToken();
    string HashToken(string token);
}
