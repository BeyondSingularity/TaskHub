using TaskHub.Helpers;
using TaskHub.Repositories;
using TaskHub.Services;
using TaskHub.UI;

namespace TaskHub;

public static class Program
{
    public static async Task Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        var dataPath = Path.Combine(AppContext.BaseDirectory, "tasks.json");
        var repository = new TaskRepository();
        var fileService = new FileService(dataPath);
        var statisticsService = new StatisticsService();
        var taskService = new TaskService(repository);

        Console.WriteLine($"Загрузка задач из {dataPath} ...");
        var loaded = await fileService.LoadAsync();
        repository.ReplaceAll(loaded);
        Console.WriteLine($"Загружено задач: {loaded.Count}");

        DeadlineHandler onOverdue = TaskDisplay.PrintOverdueNotification;
        using var monitor = new DeadlineMonitor(repository, onOverdue, TimeSpan.FromSeconds(10));
        monitor.Start();

        var menu = new ConsoleMenu(taskService, statisticsService);
        try
        {
            menu.Run();
        }
        finally
        {
            Console.WriteLine();
            Console.WriteLine($"Сохранение задач в {dataPath} ...");
            try
            {
                await fileService.SaveAsync(repository.GetAll());
                Console.WriteLine("Готово.");
            }
            catch (Exception ex)
            {
                ConsoleWriter.PrintError($"Не удалось сохранить: {ex.Message}");
            }
        }
    }
}
