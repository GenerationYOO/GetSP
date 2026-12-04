using System.Globalization;
using PlanningPoker.Models;

namespace PlanningPoker.Services.Import;

public static class ImportHelper
{
    private static readonly Dictionary<string, string> MonthMap = new(StringComparer.OrdinalIgnoreCase)
    {
        { "янв.", "01" }, { "февр.", "02" }, { "фев.", "02" },
        { "мар.", "03" }, { "марта", "03" }, { "апр.", "04" },
        { "мая", "05" },  { "май", "05" },   { "июн.", "06" },
        { "июл.", "07" }, { "авг.", "08" },  { "сент.", "09" },
        { "сен.", "09" }, { "окт.", "10" },  { "нояб.", "11" },
        { "ноя.", "11" }, { "дек.", "12" }
    };

    public static List<string> ParseTags(string? rawTags)
    {
        if (string.IsNullOrWhiteSpace(rawTags)) return new List<string>();
        return rawTags.Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(t => t.Trim())
            .Where(t => !string.IsNullOrEmpty(t))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public static TaskPriority ParsePriority(string? priority, int rowNumber, List<string> warnings)
    {
        if (string.IsNullOrWhiteSpace(priority)) return TaskPriority.Normal;

        switch (priority.Trim())
        {
            case "Обычная": return TaskPriority.Normal;
            case "Неотложная": return TaskPriority.Urgent;
            case "Критическая": return TaskPriority.Critical;
            case "Серьезная": return TaskPriority.Major;
            case "Незначительная": return TaskPriority.Minor;
            default:
                warnings.Add($"Строка {rowNumber}: неизвестный приоритет '{priority}', установлено значение 'Normal'.");
                return TaskPriority.Normal;
        }
    }

    public static int? ParseNullableInt(string? value)
    {
        if (int.TryParse(value, out var result)) return result;
        return null;
    }

    public static DateTime? ParseNullableDate(string? value, int rowNumber, string fieldName, List<string> warnings)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;

        var parts = value.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 4 && MonthMap.TryGetValue(parts[1], out var monthNumber))
        {
            var normalizedDate = $"{parts[0].PadLeft(2, '0')}.{monthNumber}.{parts[2]} {parts[3]}";
            if (DateTime.TryParseExact(normalizedDate, "dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var result))
            {
                return result;
            }
        }
        warnings.Add($"Строка {rowNumber}: некорректный формат даты '{value}' в поле '{fieldName}'.");
        return null;
    }
}