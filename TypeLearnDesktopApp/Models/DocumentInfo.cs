
namespace TypeLearnDesktopApp.Models
{
    public class DocumentInfo
    {
        public string FileName { get; set; } = string.Empty;

        public string FilePath { get; set; } = string.Empty;

        public string FileExtension { get; set; } = string.Empty;

        public long FileSize { get; set; }

        public string ExtractedText { get; set; } = string.Empty;

        public int CharacterCount =>
            ExtractedText?.Length ?? 0;
    }
}
