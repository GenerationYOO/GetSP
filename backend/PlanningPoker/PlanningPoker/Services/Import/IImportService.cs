namespace PlanningPoker.Services.Import;

public interface IImportService
{
    ImportResult ParseFile(Stream fileStream, string fileName);
}