using TaskHub.Helpers;
using TaskHub.Models;
using TaskHub.Services;

namespace TaskHub.UI;

public class ConsoleMenu
{
    private readonly TaskService _taskService;
    private readonly StatisticsService _statisticsService;

    public ConsoleMenu(TaskService taskService, StatisticsService statisticsService)
    {
        _taskService = taskService;
        _statisticsService = statisticsService;
    }

    public void Run()
    {
        while (true)
        {
            PrintMainMenu();
            var choice = InputHelper.ReadInt("> ", min: 0, max: 7);

            try
            {
                switch (choice)
                {
                    case 1: CreateTask(); break;
                    case 2: ViewMenu(); break;
                    case 3: EditTask(); break;
                    case 4: DeleteTask(); break;
                    case 5: SearchMenu(); break;
                    case 6: ShowStatistics(); break;
                    case 7: ShowHelp(); break;
                    case 0: return;
                }
            }
            catch (Exception ex)
            {
                ConsoleWriter.PrintError($"Ошибка: {ex.Message}");
            }
        }
    }

    private static void PrintMainMenu()
    {
        Console.WriteLine();
        Console.WriteLine("========= TaskHub =========");
        Console.WriteLine("1. Создать задачу");
        Console.WriteLine("2. Просмотр задач");
        Console.WriteLine("3. Редактировать задачу");
        Console.WriteLine("4. Удалить задачу");
        Console.WriteLine("5. Поиск задач");
        Console.WriteLine("6. Статистика");
        Console.WriteLine("7. Справка");
        Console.WriteLine("0. Выйти (сохранить и закрыть)");
        Console.WriteLine("===========================");
    }

    private void CreateTask()
    {
        Console.WriteLine();
        Console.WriteLine("--- Новая задача ---");
        var title = InputHelper.ReadNonEmptyString("Название: ");
        var description = InputHelper.ReadOptionalString("Описание (можно оставить пустым): ");
        var priority = InputHelper.ReadEnum<Priority>("Приоритет:");
        var status = InputHelper.ReadEnum<TaskStatus>("Статус:");
        var deadline = InputHelper.ReadDateTime("Дедлайн (yyyy-MM-dd[ HH:mm]): ");

        var task = _taskService.Create(title, description, priority, status, deadline);
        ConsoleWriter.PrintInfo($"Задача создана: {task.Id}");
    }

    private void ViewMenu()
    {
        Console.WriteLine();
        Console.WriteLine("--- Просмотр ---");
        Console.WriteLine("1. Все задачи");
        Console.WriteLine("2. Выполненные");
        Console.WriteLine("3. Невыполненные");
        Console.WriteLine("4. Только высокий приоритет");
        Console.WriteLine("0. Назад");
        var choice = InputHelper.ReadInt("> ", min: 0, max: 4);
        switch (choice)
        {
            case 1: TaskDisplay.PrintList("Все задачи", _taskService.GetAll()); break;
            case 2: TaskDisplay.PrintList("Выполненные", _taskService.GetDone()); break;
            case 3: TaskDisplay.PrintList("Невыполненные", _taskService.GetNotDone()); break;
            case 4: TaskDisplay.PrintList("Высокий приоритет", _taskService.GetHighPriority()); break;
        }
    }

    private void EditTask()
    {
        Console.WriteLine();
        Console.WriteLine("--- Редактирование ---");
        var id = InputHelper.ReadGuid("ID задачи: ");
        var task = _taskService.GetRequired(id);
        TaskDisplay.PrintTask(task);

        Console.WriteLine();
        Console.WriteLine("Что изменить?");
        Console.WriteLine("1. Название");
        Console.WriteLine("2. Описание");
        Console.WriteLine("3. Приоритет");
        Console.WriteLine("4. Статус");
        Console.WriteLine("0. Отмена");
        var choice = InputHelper.ReadInt("> ", min: 0, max: 4);
        switch (choice)
        {
            case 1:
                _taskService.UpdateTitle(id, InputHelper.ReadNonEmptyString("Новое название: "));
                ConsoleWriter.PrintInfo("Название обновлено.");
                break;
            case 2:
                _taskService.UpdateDescription(id, InputHelper.ReadOptionalString("Новое описание: "));
                ConsoleWriter.PrintInfo("Описание обновлено.");
                break;
            case 3:
                _taskService.UpdatePriority(id, InputHelper.ReadEnum<Priority>("Новый приоритет:"));
                ConsoleWriter.PrintInfo("Приоритет обновлён.");
                break;
            case 4:
                _taskService.UpdateStatus(id, InputHelper.ReadEnum<TaskStatus>("Новый статус:"));
                ConsoleWriter.PrintInfo("Статус обновлён.");
                break;
        }
    }

    private void DeleteTask()
    {
        Console.WriteLine();
        Console.WriteLine("--- Удаление ---");
        var id = InputHelper.ReadGuid("ID задачи: ");
        var task = _taskService.GetRequired(id);
        TaskDisplay.PrintTask(task);
        if (!InputHelper.ReadYesNo("Удалить эту задачу?"))
        {
            ConsoleWriter.PrintInfo("Отменено.");
            return;
        }
        _taskService.Delete(id);
        ConsoleWriter.PrintInfo("Задача удалена.");
    }

    private void SearchMenu()
    {
        Console.WriteLine();
        Console.WriteLine("--- Поиск ---");
        Console.WriteLine("1. По названию (подстрока)");
        Console.WriteLine("2. По статусу");
        Console.WriteLine("3. По приоритету");
        Console.WriteLine("0. Назад");
        var choice = InputHelper.ReadInt("> ", min: 0, max: 3);
        switch (choice)
        {
            case 1:
                var sub = InputHelper.ReadNonEmptyString("Подстрока: ");
                TaskDisplay.PrintList($"Поиск по названию: \"{sub}\"", _taskService.SearchByTitle(sub));
                break;
            case 2:
                var status = InputHelper.ReadEnum<TaskStatus>("Статус:");
                TaskDisplay.PrintList($"Статус: {status}", _taskService.SearchByStatus(status));
                break;
            case 3:
                var priority = InputHelper.ReadEnum<Priority>("Приоритет:");
                TaskDisplay.PrintList($"Приоритет: {priority}", _taskService.SearchByPriority(priority));
                break;
        }
    }

    private void ShowStatistics()
    {
        var stats = _statisticsService.Compute(_taskService.GetAll());
        TaskDisplay.PrintStatistics(stats);
    }

    private static void ShowHelp()
    {
        Console.WriteLine();
        Console.WriteLine("--- Справка ---");
        Console.WriteLine("Управляйте задачами через пункты меню. ID копируется из карточки задачи.");
        Console.WriteLine("Фоновый мониторинг раз в несколько (по умолчанию 10) секунд сообщает о просроченных задачах.");
        Console.WriteLine("При выходе (через пункт 0) задачи сохраняются в tasks.json.");
    }
}
