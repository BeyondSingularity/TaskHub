using TaskHub.Models;
using TaskHub.Repositories;

namespace TaskHub.Services;

public class TaskService
{
    private readonly TaskRepository _repository;

    public TaskService(TaskRepository repository)
    {
        _repository = repository;
    }

    public TaskItem Create(string title, string description, Priority priority, TaskStatus status, DateTime deadline)
    {
        var task = new TaskItem
        {
            Title = title.Trim(),
            Description = description?.Trim() ?? string.Empty,
            Priority = priority,
            Status = status,
            Deadline = deadline
        };
        _repository.Add(task);
        return task;
    }

    public TaskItem GetRequired(Guid id)
    {
        return _repository.GetById(id)
            ?? throw new KeyNotFoundException($"Задача с идентификатором {id} не найдена.");
    }

    public void UpdateTitle(Guid id, string title)
    {
        var task = GetRequired(id);
        task.Title = title.Trim();
        _repository.Update(task);
    }

    public void UpdateDescription(Guid id, string description)
    {
        var task = GetRequired(id);
        task.Description = description?.Trim() ?? string.Empty;
        _repository.Update(task);
    }

    public void UpdatePriority(Guid id, Priority priority)
    {
        var task = GetRequired(id);
        task.Priority = priority;
        _repository.Update(task);
    }

    public void UpdateStatus(Guid id, TaskStatus status)
    {
        var task = GetRequired(id);
        task.Status = status;
        _repository.Update(task);
    }

    public void Delete(Guid id)
    {
        if (!_repository.Remove(id))
            throw new KeyNotFoundException($"Задача с идентификатором {id} не найдена.");
    }

    public IReadOnlyList<TaskItem> GetAll() => _repository.GetAll();

    public IReadOnlyList<TaskItem> GetDone() => _repository.GetByStatus(TaskStatus.Done);

    public IReadOnlyList<TaskItem> GetNotDone() =>
        _repository.GetAll().Where(t => t.Status != TaskStatus.Done).ToList();

    public IReadOnlyList<TaskItem> GetHighPriority() => _repository.GetByPriority(Priority.High);

    public IReadOnlyList<TaskItem> SearchByTitle(string substring) => _repository.Search(substring);

    public IReadOnlyList<TaskItem> SearchByStatus(TaskStatus status) => _repository.GetByStatus(status);

    public IReadOnlyList<TaskItem> SearchByPriority(Priority priority) => _repository.GetByPriority(priority);
}
