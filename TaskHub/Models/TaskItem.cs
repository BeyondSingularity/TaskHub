using System.Text.Json.Serialization;

namespace TaskHub.Models;

public class TaskItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Priority Priority { get; set; } = Priority.Medium;
    public TaskStatus Status { get; set; } = TaskStatus.New;
    public DateTime Deadline { get; set; } = DateTime.Now.AddDays(1);
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    [JsonIgnore]
    public bool IsOverdue => Status != TaskStatus.Done && Deadline < DateTime.Now;
}
