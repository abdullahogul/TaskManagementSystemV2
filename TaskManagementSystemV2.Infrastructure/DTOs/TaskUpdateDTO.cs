namespace TaskManagementSystemV2.Infrastructure.DTOs;

public class TaskUpdateDTO
{
    public Guid Id { get; set; }
    public Guid AssignedDepartmentId { get; set; }
    public int Status { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string RejectReason { get; set; }
    public bool IsDeleted { get; set; }
}