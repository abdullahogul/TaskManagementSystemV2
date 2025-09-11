namespace TaskManagementSystemV2.Application.HasherService;

public interface IHasherService
{
    string Hash(string password);
    bool Verify(string password, string hashedPassword);
}