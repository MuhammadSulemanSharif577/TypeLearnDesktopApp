
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

using TypeLearnDesktopApp.Helpers;
using TypeLearnDesktopApp.Models;
using TypeLearnDesktopApp.Services;

namespace TypeLearnDesktopApp.ViewModels
{
    public class AIContentGeneratorViewModel : INotifyPropertyChanged
    {
        private readonly OllamaService _ollamaService;

        private string _selectedDomain = "Computer Science";
        private string _topic = "";
        private string _selectedDifficulty = "Intermediate";

        // Keep the TextBox value as a string while the user types.
        private string _wordCountText = "150";

        private string _generatedPassage = "";
        private string _statusMessage = "";
        private bool _isBusy;

        public event PropertyChangedEventHandler? PropertyChanged;

        public AIContentGeneratorViewModel()
        {
            _ollamaService = new OllamaService();

            GenerateCommand = new RelayCommand(
                async () => await GeneratePassageAsync(),
                () => !IsBusy &&
                      !string.IsNullOrWhiteSpace(Topic));
        }

        public string[] Domains { get; } =
        {
            "Computer Science",
            "Artificial Intelligence",
            "Cybersecurity",
            "Software Engineering",
            "Networking",
            "Data Science",
            "Information Technology",
            "General Knowledge"
        };

        public string[] DifficultyLevels { get; } =
        {
            "Beginner",
            "Intermediate",
            "Advanced"
        };

        public string SelectedDomain
        {
            get => _selectedDomain;
            set => SetProperty(ref _selectedDomain, value);
        }

        public string Topic
        {
            get => _topic;
            set
            {
                SetProperty(ref _topic, value);
                GenerateCommand.RaiseCanExecuteChanged();
            }
        }

        public string SelectedDifficulty
        {
            get => _selectedDifficulty;
            set => SetProperty(ref _selectedDifficulty, value);
        }

        // TextBox binds to this string property.
        public string WordCountText
        {
            get => _wordCountText;
            set => SetProperty(ref _wordCountText, value);
        }

        // Numeric value used by the AI request.
        public int WordCount
        {
            get
            {
                return int.TryParse(WordCountText, out int count)
                    ? count
                    : 0;
            }
        }

        public string GeneratedPassage
        {
            get => _generatedPassage;
            set => SetProperty(ref _generatedPassage, value);
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public bool IsBusy
        {
            get => _isBusy;
            set
            {
                if (_isBusy != value)
                {
                    SetProperty(ref _isBusy, value);
                    GenerateCommand.RaiseCanExecuteChanged();
                }
            }
        }

        public RelayCommand GenerateCommand { get; }

        private void SetProperty<T>(
            ref T field,
            T value,
            [CallerMemberName] string? propertyName = null)
        {
            if (Equals(field, value))
                return;

            field = value;

            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }

        private async Task GeneratePassageAsync()
        {
            if (string.IsNullOrWhiteSpace(Topic))
            {
                StatusMessage = "Please enter a topic.";
                return;
            }

            if (!int.TryParse(WordCountText, out int wordCount) ||
                wordCount < 50 ||
                wordCount > 1000)
            {
                StatusMessage =
                    "Please enter a valid word count between 50 and 1000.";

                return;
            }

            try
            {
                IsBusy = true;

                GeneratedPassage = "";
                StatusMessage = "AI is generating your passage...";

                var request = new AIContentRequest
                {
                    Domain = SelectedDomain,
                    Topic = Topic.Trim(),
                    Difficulty = SelectedDifficulty,
                    WordCount = wordCount
                };

                var progress = new Progress<string>(partialText =>
                {
                    GeneratedPassage = partialText;
                });

                await _ollamaService.GeneratePassageAsync(
                    request,
                    progress);

                StatusMessage = "Passage generated successfully!";
            }
            catch (Exception ex)
            {
                StatusMessage = ex.Message;
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
