using TaskHub.Models;

namespace TaskHub.Repositories;

public class TaskRepository : IRepository<TaskItem>
{
    private readonly List<TaskItem> _tasks = new();
    private readonly object _lock = new();

    public void Add(TaskItem item)
    {
        lock (_lock)
        {
            _tasks.Add(item);
        }
    }

    public bool Remove(Guid id)
    {
        lock (_lock)
        {
            var idx = _tasks.FindIndex(t => t.Id == id);
            if (idx < 0) return false;
            _tasks.RemoveAt(idx);
            return true;
        }
    }

    public TaskItem? GetById(Guid id)
    {
        lock (_lock)
        {
            return _tasks.FirstOrDefault(t => t.Id == id);
        }
    }

    public IReadOnlyList<TaskItem> GetAll()
    {
        lock (_lock)
        {
            return _tasks.ToList();
        }
    }

    public bool Update(TaskItem item)
    {
        lock (_lock)
        {
            var idx = _tasks.FindIndex(t => t.Id == item.Id);
            if (idx < 0) return false;
            _tasks[idx] = item;
            return true;
        }
    }

    public void ReplaceAll(IEnumerable<TaskItem> items)
    {
        lock (_lock)
        {
            _tasks.Clear();
            _tasks.AddRange(items);
        }
    }

    public IReadOnlyList<TaskItem> GetByStatus(TaskStatus status)
    {
        lock (_lock)
        {
            return _tasks.Where(t => t.Status == status).ToList();
        }
    }

    public IReadOnlyList<TaskItem> GetByPriority(Priority priority)
    {
        lock (_lock)
        {
            return _tasks.Where(t => t.Priority == priority).ToList();
        }
    }

    public IReadOnlyList<TaskItem> Search(string titleSubstring)
    {
        if (string.IsNullOrWhiteSpace(titleSubstring))
            return GetAll();

        lock (_lock)
        {
            return _tasks
                .Where(t => t.Title.Contains(titleSubstring, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
    }
}
