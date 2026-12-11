
using System.Windows.Media;

namespace TypeLearnDesktopApp.ViewModels
{
    public class TypingCharacterViewModel
    {
        public char Character { get; set; }
        public bool IsCurrent { get; set; }

        public string DisplayCharacter =>
            Character == ' ' ? "\u00A0" :
            Character == '\n' ? "\u00A0" :
            Character.ToString();

        public Brush Foreground { get; set; } = Brushes.DarkSlateGray;
    }
}
