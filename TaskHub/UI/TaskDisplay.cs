using TaskHub.Helpers;
using TaskHub.Models;
using TaskHub.Services;

namespace TaskHub.UI;

public static class TaskDisplay
{


    public static void PrintTask(TaskItem task)
    {
        lock (ConsoleWriter.Lock)
        {
            Console.WriteLine(new string('-', 60));
            Console.WriteLine($"ID:          {task.Id}");
            Console.WriteLine($"Название:    {task.Title}");
            Console.WriteLine($"Описание:    {(string.IsNullOrEmpty(task.Description) ? "(нет)" : task.Description)}");

            Console.Write("Приоритет:   ");
            ConsoleWriter.WriteWithColor(task.Priority.ToString(), PriorityColor(task.Priority));
            Console.WriteLine();

            Console.Write("Статус:      ");
            ConsoleWriter.WriteWithColor(task.Status.ToString(), StatusColor(task.Status));
            Console.WriteLine();

            Console.Write("Дедлайн:     ");
            if (task.IsOverdue)
                ConsoleWriter.WriteWithColor($"{DateHelper.Format(task.Deadline)}  (просрочена)", ConsoleColor.Yellow);
            else
                Console.Write(DateHelper.Format(task.Deadline));
            Console.WriteLine();

            Console.WriteLine($"Создана:     {DateHelper.Format(task.CreatedAt)}");
        }
    }

    public static void PrintList(string header, IReadOnlyList<TaskItem> tasks)
    {
        lock (ConsoleWriter.Lock)
        {
            Console.WriteLine();
            Console.WriteLine($"=== {header} ({tasks.Count}) ===");
            if (tasks.Count == 0)
            {
                Console.WriteLine("  (список пуст)");
                return;
            }
        }
        foreach (var task in tasks)
            PrintTask(task);
        lock (ConsoleWriter.Lock)
        {
            Console.WriteLine(new string('-', 60));
        }
    }

    public static void PrintStatistics(TaskStatistics stats)
    {
        lock (ConsoleWriter.Lock)
        {
            Console.WriteLine();
            Console.WriteLine("=== Статистика ===");
            Console.WriteLine($"  Всего задач:      {stats.Total}");
            Console.WriteLine($"  Выполнено:        {stats.Done}");
            Console.Write("  Просрочено:       ");
            ConsoleWriter.WriteWithColor(stats.Overdue.ToString(), stats.Overdue > 0 ? ConsoleColor.Yellow : ConsoleColor.Gray);
            Console.WriteLine();
            Console.WriteLine("  По приоритету:");
            foreach (var (priority, count) in stats.ByPriority)
            {
                Console.Write($"    {priority,-7} ");
                ConsoleWriter.WriteWithColor(count.ToString(), PriorityColor(priority));
                Console.WriteLine();
            }
        }
    }

    public static void PrintOverdueNotification(TaskItem task)
    {
        lock (ConsoleWriter.Lock)
        {
            var message = $"Просрочена задача: \"{task.Title}\" (дедлайн {DateHelper.Format(task.Deadline)}, ID {task.Id})\n";
            ConsoleWriter.WriteWithColor(message, ConsoleColor.Yellow);
            Console.Write("> ");
        }
    }

    private static ConsoleColor PriorityColor(Priority p) => p switch
    {
        Priority.High => ConsoleColor.Red,
        Priority.Medium => ConsoleColor.Yellow,
        Priority.Low => ConsoleColor.Gray,
        _ => ConsoleColor.White
    };

    private static ConsoleColor StatusColor(TaskStatus s) => s switch
    {
        TaskStatus.Done => ConsoleColor.Green,
        TaskStatus.InProgress => ConsoleColor.Cyan,
        TaskStatus.New => ConsoleColor.White,
        _ => ConsoleColor.White
    };
}
