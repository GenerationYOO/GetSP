using PlanningPoker.Models;

namespace PlanningPoker.Services.Import;

public class ImportService : IImportService
{
    private readonly IEnumerable<IFileParser> parsers;

    public ImportService(IEnumerable<IFileParser> parsers)
    {
        this.parsers = parsers;
    }

    public ImportResult ParseFile(Stream fileStream, string fileName)
    {
        var extension = Path.GetExtension(fileName).ToLowerInvariant();

        IFileParser? parser = extension switch
        {
            ".csv" => parsers.OfType<CsvParser>().FirstOrDefault(),
            ".xlsx" => parsers.OfType<ExcelParser>().FirstOrDefault(),
            _ => null
        };

        if (parser == null)
            throw new FileValidationException($"Формат файла '{extension}' не поддерживается. Используйте CSV или XLSX.");
        return parser.Parse(fileStream);
    }
}