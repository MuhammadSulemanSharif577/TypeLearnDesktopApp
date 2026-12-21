
using System.Windows.Media;
using TypeLearnDesktopApp.Helpers;

namespace TypeLearnDesktopApp.ViewModels
{
    public class TypingCharacterViewModel : ViewModelBase
    {
        private char _character;
        private Brush _foreground = Brushes.DarkSlateGray;
        private bool _isCurrent;

        public char Character
        {
            get => _character;
            set
            {
                if (SetProperty(ref _character, value))
                {
                    OnPropertyChanged(nameof(DisplayCharacter));
                }
            }
        }

        public string DisplayCharacter =>
            Character == ' ' ? "\u00A0" : Character.ToString();

        public Brush Foreground
        {
            get => _foreground;
            set => SetProperty(ref _foreground, value);
        }

        public bool IsCurrent
        {
            get => _isCurrent;
            set => SetProperty(ref _isCurrent, value);
        }
    }
}
