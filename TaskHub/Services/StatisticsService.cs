using TaskHub.Models;

namespace TaskHub.Services;

public record TaskStatistics(
    int Total,
    int Done,
    int Overdue,
    IReadOnlyDictionary<Priority, int> ByPriority);

public class StatisticsService
{
    public TaskStatistics Compute(IEnumerable<TaskItem> tasks)
    {
        var list = tasks.ToList();

        var byPriority = new Dictionary<Priority, int>
        {
            [Priority.Low] = 0,
            [Priority.Medium] = 0,
            [Priority.High] = 0
        };
        foreach (var task in list)
            byPriority[task.Priority]++;

        var done = list.Count(t => t.Status == TaskStatus.Done);
        var overdue = list.Count(t => t.IsOverdue);

        return new TaskStatistics(list.Count, done, overdue, byPriority);
    }
}
