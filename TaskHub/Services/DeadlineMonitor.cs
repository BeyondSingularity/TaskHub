using TaskHub.Models;
using TaskHub.Repositories;

namespace TaskHub.Services;

public delegate void DeadlineHandler(TaskItem overdueTask);

public class DeadlineMonitor : IDisposable
{
    private readonly TaskRepository _repository;
    private readonly DeadlineHandler _onOverdue;
    private readonly TimeSpan _interval;
    private readonly CancellationTokenSource _cts = new();
    private readonly HashSet<Guid> _alreadyNotified = new();
    private Task? _loopTask;
    private bool _disposed;

    public DeadlineMonitor(TaskRepository repository, DeadlineHandler onOverdue, TimeSpan interval)
    {
        _repository = repository;
        _onOverdue = onOverdue;
        _interval = interval;
    }

    public void Start()
    {
        if (_loopTask is not null)
            return;
        _loopTask = Task.Run(() => RunLoopAsync(_cts.Token));
    }

    private async Task RunLoopAsync(CancellationToken token)
    {
        try
        {
            while (!token.IsCancellationRequested)
            {
                CheckOnce();
                await Task.Delay(_interval, token);
            }
        }
        catch (OperationCanceledException)
        {
        }
    }

    private void CheckOnce()
    {
        foreach (var task in _repository.GetAll())
        {
            if (!task.IsOverdue)
            {
                _alreadyNotified.Remove(task.Id);
                continue;
            }
            if (_alreadyNotified.Add(task.Id))
            {
                try
                {
                    _onOverdue(task);
                }
                catch
                {
                }
            }
        }
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _cts.Cancel();
        _loopTask?.Wait(TimeSpan.FromSeconds(2));
        _cts.Dispose();
    }
}
