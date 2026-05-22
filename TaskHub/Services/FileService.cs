using System.Text.Json;
using System.Text.Json.Serialization;
using TaskHub.Helpers;
using TaskHub.Models;

namespace TaskHub.Services;

public class FileService
{
    private readonly string _path;
    private readonly JsonSerializerOptions _options;

    public FileService(string path)
    {
        _path = path;
        _options = new JsonSerializerOptions
        {
            WriteIndented = true,
            Converters = { new JsonStringEnumConverter() }
        };
    }

    public async Task SaveAsync(IEnumerable<TaskItem> tasks, CancellationToken cancellationToken = default)
    {
        try
        {
            await using var stream = File.Create(_path);
            await JsonSerializer.SerializeAsync(stream, tasks, _options, cancellationToken);
        }
        catch (UnauthorizedAccessException ex)
        {
            throw new InvalidOperationException($"Нет прав на запись в файл '{_path}'.", ex);
        }
        catch (IOException ex)
        {
            throw new InvalidOperationException($"Ошибка записи в файл '{_path}': {ex.Message}", ex);
        }
    }

    public async Task<List<TaskItem>> LoadAsync(CancellationToken cancellationToken = default)
    {
        if (!File.Exists(_path))
            return new List<TaskItem>();

        try
        {
            await using var stream = File.OpenRead(_path);
            if (stream.Length == 0)
                return new List<TaskItem>();

            var tasks = await JsonSerializer.DeserializeAsync<List<TaskItem>>(stream, _options, cancellationToken);
            return tasks ?? new List<TaskItem>();
        }
        catch (JsonException ex)
        {
            ConsoleWriter.PrintError($"Файл '{_path}' повреждён ({ex.Message}). Загружаем пустой список.");
            return new List<TaskItem>();
        }
        catch (IOException ex)
        {
            ConsoleWriter.PrintError($"Не удалось прочитать '{_path}': {ex.Message}. Загружаю пустой список.");
            return new List<TaskItem>();
        }
    }
}
