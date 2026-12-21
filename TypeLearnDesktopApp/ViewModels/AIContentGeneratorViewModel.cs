
using System;
using System.ComponentModel;
using System.Threading.Tasks;

using TypeLearnDesktopApp.Helpers;
using TypeLearnDesktopApp.Models;
using TypeLearnDesktopApp.Services;

namespace TypeLearnDesktopApp.ViewModels
{
    public class AIContentGeneratorViewModel : ViewModelBase
    {
        private readonly OllamaService _ollamaService;

        private string _selectedDomain = "Computer Science";
        private string _topic = "";
        private string _selectedDifficulty = "Intermediate";
        private int _wordCount = 150;
        private string _generatedPassage = "";
        private string _statusMessage = "";
        private bool _isBusy;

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
                if (SetProperty(ref _topic, value))
                    GenerateCommand.RaiseCanExecuteChanged();
            }
        }

        public string SelectedDifficulty
        {
            get => _selectedDifficulty;
            set => SetProperty(ref _selectedDifficulty, value);
        }

        public int WordCount
        {
            get => _wordCount;
            set => SetProperty(ref _wordCount, value);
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
                if (SetProperty(ref _isBusy, value))
                    GenerateCommand.RaiseCanExecuteChanged();
            }
        }

        public RelayCommand GenerateCommand { get; }


        private async Task GeneratePassageAsync()
        {
            if (string.IsNullOrWhiteSpace(Topic))
            {
                StatusMessage = "Please enter a topic.";
                return;
            }

            if (WordCount < 50 || WordCount > 1000)
            {
                StatusMessage = "Word count must be between 50 and 1000.";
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
                    WordCount = WordCount
                };

                // Receive generated text progressively.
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
