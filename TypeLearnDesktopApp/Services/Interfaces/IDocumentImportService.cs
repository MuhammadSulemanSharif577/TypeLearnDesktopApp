
namespace TypeLearnDesktopApp.Services.Interfaces
{
    public interface IDocumentImportService
    {
        Task<string> ExtractTextAsync(string filePath);
    }
}
