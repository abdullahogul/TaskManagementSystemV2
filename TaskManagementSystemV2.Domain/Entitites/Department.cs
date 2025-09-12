namespace TaskManagementSystemV2.Domain.Entitites;

public class Department : BaseEntity
{
    public required string Name { get; set; }
    public List<User>? Users { get; set; } 
}