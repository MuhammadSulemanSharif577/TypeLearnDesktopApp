
using System.IO;
using System.Text;
using TypeLearnDesktopApp.Services.Interfaces;

namespace TypeLearnDesktopApp.Services
{
    public class DocumentImportService : IDocumentImportService
    {
        public async Task<string> ExtractTextAsync(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException(
                    "The selected document could not be found.");
            }

            string extension = Path.GetExtension(filePath)
                .ToLowerInvariant();

            if (extension != ".txt")
            {
                throw new NotSupportedException(
                    "Only TXT documents are supported currently.");
            }

            string extractedText = await File.ReadAllTextAsync(
                filePath,
                Encoding.UTF8);

            if (string.IsNullOrWhiteSpace(extractedText))
            {
                throw new InvalidDataException(
                    "The selected document does not contain readable text.");
            }

            return extractedText;
        }
    }
}
