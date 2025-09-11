namespace TaskManagementSystemV2.Application.JWTService;

public interface IJwtService
{
    string GenerateToken(User user);
}