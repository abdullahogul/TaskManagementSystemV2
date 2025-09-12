namespace TaskManagementSystemV2.Infrastructure.Services.JwtService;

public interface IJwtService
{
    string GenerateToken(User user);
}