namespace TaskManagementSystemV2.Infrastructure.Services.HasherService;

public interface IHasherService
{
    string Hash(string password);
    bool Verify(string password, string hashedPassword);
}