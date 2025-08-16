namespace BlazorMcqCreator.Services
{
    public interface IFileParserService
    {
        Task<string> ParseFileAsync(Stream fileStream, string fileName);
    }
}
