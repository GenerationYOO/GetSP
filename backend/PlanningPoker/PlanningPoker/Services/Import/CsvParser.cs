using Microsoft.VisualBasic.FileIO;
using PlanningPoker.Models;

namespace PlanningPoker.Services.Import;

public class CsvParser : IFileParser
{
    private const int MaxTasksLimit = 500;

    public ImportResult Parse(Stream fileStream)
    {
        var result = new ImportResult();
        var orderCounter = 1;

        using var reader = new StreamReader(fileStream);
        var content = reader.ReadToEnd().TrimStart('\uFEFF');

        if (string.IsNullOrWhiteSpace(content))
            throw new FileValidationException("Загруженный файл пуст.");

        if (content.StartsWith("\"\"\""))
        {
            var lines = content.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
            for (int i = 0; i < lines.Length; i++)
            {
                var line = lines[i].Trim();
                if (line.StartsWith("\"") && line.EndsWith("\"") && line.Length >= 2)
                    lines.SetValue(line[1..^1].Replace("\"\"", "\""), i);
            }
            content = string.Join("\n", lines);
        }

        var firstLine = content.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? "";
        var delimiter = firstLine.Count(c => c == ';') > firstLine.Count(c => c == ',') ? ";" : ",";

        using var stringReader = new StringReader(content);
        using var parser = new TextFieldParser(stringReader);
        parser.SetDelimiters(delimiter);
        parser.HasFieldsEnclosedInQuotes = true;

        if (parser.EndOfData)
            throw new FileValidationException("В файле отсутствует строка заголовков.");

        var rawHeaders = parser.ReadFields();
        if (rawHeaders == null || rawHeaders.Length == 0)
            throw new FileValidationException("Не удалось прочитать заголовки файла.");

        var columns = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        for (int i = 0; i < rawHeaders.Length; i++)
        {
            var cleanHeader = rawHeaders.ElementAt(i).Trim('\uFEFF', ' ', '"', '\r', '\n');
            if (!string.IsNullOrEmpty(cleanHeader))
                columns[cleanHeader] = i;
        }

        var list = new string[] { "ID задачи", "Заголовок" };

        foreach (var column in list)
        {
            if (!columns.ContainsKey(column))
                throw new FileValidationException($"Отсутствует обязательный столбец '{column}'.");
        }

        var rowNumber = 1;
        while (!parser.EndOfData)
        {
            rowNumber++;
            var fields = parser.ReadFields();
            if (fields == null) continue;

            var externalId = GetVal(fields, "ID задачи", columns);
            var title = GetVal(fields, "Заголовок", columns);

            if (string.IsNullOrWhiteSpace(externalId))
            {
                result.Warnings.Add($"Строка {rowNumber}: пропущена, так как отсутствует 'ID задачи'.");
                continue;
            }

            if (string.IsNullOrWhiteSpace(title))
            {
                result.Warnings.Add($"Строка {rowNumber} (ID: {externalId}): пропущена, так как отсутствует 'Заголовок'.");
                continue;
            }

            if (result.Tasks.Count >= MaxTasksLimit)
                throw new FileValidationException($"Превышено максимальное количество задач ({MaxTasksLimit}).");

            var task = new ImportedTaskDto
            {
                ExternalId = externalId,
                Title = title.Length > 255 ? title[..255] : title,
                Project = GetVal(fields, "Проект", columns),
                Tags = ImportHelper.ParseTags(GetVal(fields, "Теги", columns)),
                Reporter = GetVal(fields, "Заявитель", columns),
                Type = GetVal(fields, "Тип", columns),
                State = GetVal(fields, "Состояние", columns),
                Assignee = GetVal(fields, "Исполнитель", columns),
                OriginalEstimation = GetVal(fields, "Original estimation", columns),
                Sprints = GetVal(fields, "Sprints", columns),
                IdealDays = GetVal(fields, "Ideal days", columns),
                Description = GetVal(fields, "Описание", columns),
                StoryPoints = ImportHelper.ParseNullableInt(GetVal(fields, "Story points", columns)),
                Votes = ImportHelper.ParseNullableInt(GetVal(fields, "Голоса", columns)),
                CreatedAtSource = ImportHelper.ParseNullableDate(GetVal(fields, "Создана", columns), rowNumber, "Создана", result.Warnings),
                UpdatedAtSource = ImportHelper.ParseNullableDate(GetVal(fields, "Обновлена", columns), rowNumber, "Обновлена", result.Warnings),
                IsCompleted = !string.IsNullOrWhiteSpace(GetVal(fields, "Завершенная", columns)),
                Priority = ImportHelper.ParsePriority(GetVal(fields, "Приоритет", columns), rowNumber, result.Warnings),
                Order = orderCounter++
            };

            result.Tasks.Add(task);
        }

        return result;
    }

    private static string? GetVal(string[] fields, string colName, Dictionary<string, int> columns)
    {
        if (!columns.TryGetValue(colName, out var idx) || idx >= fields.Length)
            return null;
        var val = fields[idx]?.Trim();
        return string.IsNullOrWhiteSpace(val) ? null : val;
    }
}