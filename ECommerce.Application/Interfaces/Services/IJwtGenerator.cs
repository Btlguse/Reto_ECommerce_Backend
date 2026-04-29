namespace ECommerce.Application.Interfaces;

public interface IJwtGenerator
{
    string GenerateToken(int userId, string username, string role);
}
