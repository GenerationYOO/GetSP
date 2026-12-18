using ClosedXML.Excel;
using PlanningPoker.Models;

namespace PlanningPoker.Services.Import;

public class ExcelParser : IFileParser
{
    private const int MaxTasksLimit = 500;

    public ImportResult Parse(Stream fileStream)
    {
        using var workbook = new XLWorkbook(fileStream);
        var result = new ImportResult();
        var orderCounter = 1;

        var sheet = workbook.Worksheets.FirstOrDefault();
        if (sheet == null)
            throw new FileValidationException("Excel-файл не содержит листов.");

        var headersRow = sheet.FirstRowUsed();
        if (headersRow == null)
            throw new FileValidationException("В файле отсутствует строка заголовков.");

        var columns = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        foreach (var cell in headersRow.CellsUsed())
        {
            var headerName = cell.GetString().Trim().Trim('\uFEFF', ' ', '"');
            if (!string.IsNullOrEmpty(headerName))
                columns[headerName] = cell.Address.ColumnNumber;
        }

        var list = new string[] { "ID задачи", "Заголовок" };

        foreach (var column in list)
        {
            if (!columns.ContainsKey(column))
                throw new FileValidationException($"Отсутствует обязательный столбец '{column}'.");
        }

        foreach (var row in sheet.RowsUsed().Skip(1))
        {
            var rowNumber = row.RowNumber();
            var externalId = GetCellString(row, columns, "ID задачи");
            var title = GetCellString(row, columns, "Заголовок");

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
                Project = GetCellString(row, columns, "Проект"),
                Tags = ImportHelper.ParseTags(GetCellString(row, columns, "Теги")),
                Reporter = GetCellString(row, columns, "Заявитель"),
                Type = GetCellString(row, columns, "Тип"),
                State = GetCellString(row, columns, "Состояние"),
                Assignee = GetCellString(row, columns, "Исполнитель"),
                OriginalEstimation = GetCellString(row, columns, "Original estimation"),
                Sprints = GetCellString(row, columns, "Sprints"),
                IdealDays = GetCellString(row, columns, "Ideal days"),
                Description = GetCellString(row, columns, "Описание"),
                StoryPoints = ImportHelper.ParseNullableInt(GetCellString(row, columns, "Story points")),
                Votes = ImportHelper.ParseNullableInt(GetCellString(row, columns, "Голоса")),
                CreatedAtSource = GetCellDate(row, columns, "Создана", rowNumber, result.Warnings),
                UpdatedAtSource = GetCellDate(row, columns, "Обновлена", rowNumber, result.Warnings),
                IsCompleted = !string.IsNullOrWhiteSpace(GetCellString(row, columns, "Завершенная")),
                Priority = ImportHelper.ParsePriority(GetCellString(row, columns, "Приоритет"), rowNumber, result.Warnings),
                Order = orderCounter++
            };

            result.Tasks.Add(task);
        }

        return result;
    }

    private static string? GetCellString(IXLRow row, Dictionary<string, int> columns, string columnName)
    {
        if (!columns.TryGetValue(columnName, out var colIndex))
            return null;

        var value = row.Cell(colIndex).GetString();
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    private static DateTime? GetCellDate(IXLRow row, Dictionary<string, int> columns, string columnName, int rowNumber, List<string> warnings)
    {
        if (!columns.TryGetValue(columnName, out var colIndex))
            return null;

        var cell = row.Cell(colIndex);
        if (cell.IsEmpty())
            return null;

        if (cell.TryGetValue<DateTime>(out var excelDate))
            return DateTime.SpecifyKind(excelDate, DateTimeKind.Utc);

        return ImportHelper.ParseNullableDate(cell.GetString(), rowNumber, columnName, warnings);
    }
}