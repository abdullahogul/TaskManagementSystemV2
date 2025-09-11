namespace TaskManagementSystemV2.Domain.Entitites;

public class Department : BaseEntity
{
    public string? Name { get; set; }
    public List<User>? Users { get; set; } 
}