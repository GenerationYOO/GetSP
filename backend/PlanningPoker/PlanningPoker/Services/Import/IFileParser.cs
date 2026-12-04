namespace PlanningPoker.Services.Import;

public interface IFileParser
{
    ImportResult Parse(Stream fileStream);
}