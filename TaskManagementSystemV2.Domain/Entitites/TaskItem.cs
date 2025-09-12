using System.ComponentModel.DataAnnotations;

namespace TaskManagementSystemV2.Domain.Entitites;

public class TaskItem : BaseEntity
{
    public Status Status { get; set; }
    public required string Title { get; set; }
    public required string Description { get; set; }
    public string? RejectReason { get; set; }
    public Guid CreatedByUserId { get; set; }
    public Guid AssignedDepartmentId { get; set; }
}