
namespace TypeLearnDesktopApp.Models
{
    public class AIContentRequest
    {
        public string Domain { get; set; } = "";
        public string Topic { get; set; } = "";
        public string Difficulty { get; set; } = "Intermediate";
        public int WordCount { get; set; } = 150;
    }
}
