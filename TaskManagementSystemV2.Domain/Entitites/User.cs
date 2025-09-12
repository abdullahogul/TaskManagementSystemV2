namespace TaskManagementSystemV2.Domain.Entitites;

public class User : BaseEntity
{
    public required string Name { get; set; }
    public required string Surname { get; set; }
    public required string Email { get; set; }
    public required string Password { get; set; }
    public required string Title { get; set; }
    public required string Role { get; set; }
    public Guid DepartmentId { get; set; }
}