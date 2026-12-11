
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows.Media;
using TypeLearnDesktopApp.Helpers;

namespace TypeLearnDesktopApp.ViewModels
{
    public class TypingPracticeViewModel : ViewModelBase
    {
        private readonly Stopwatch _stopwatch = new();
        public event Action? PracticeCompleted;
        private string _targetText = string.Empty;
        private string _typedText = string.Empty;
        private string _statusMessage = "Press Start Practice to begin.";

        private bool _isStarted;
        private bool _isCompleted;

        private double _accuracy;
        private double _wpm;
        private double _progressPercentage;

        private int _errorCount;
        private int _correctCharacters;

        // Tracks every character attempt, including corrected mistakes.
        private int _totalCharacterAttempts;

        private string _elapsedTime = "00:00";

        public TypingPracticeViewModel(string targetText)
        {
            TargetText = targetText ?? string.Empty;

            UpdateCharacterDisplay();

            StartCommand = new RelayCommand(
                StartPractice,
                () => !IsStarted && !IsCompleted);

            RestartCommand = new RelayCommand(RestartPractice);
        }

        public ObservableCollection<TypingCharacterViewModel>
            Characters
        { get; } = new();

        public string TargetText
        {
            get => _targetText;
            set => SetProperty(ref _targetText, value);
        }

        public string TypedText
        {
            get => _typedText;
            set
            {
                if (IsCompleted || !IsStarted)
                    return;

                if (_typedText == value)
                    return;

                string newText = value ?? string.Empty;

                // Prevent typing beyond the passage length.
                if (newText.Length > TargetText.Length)
                {
                    newText = newText.Substring(0, TargetText.Length);
                }

                RecordNewCharacterAttempts(_typedText, newText);

                if (SetProperty(ref _typedText, newText))
                {
                    ProcessTyping();
                }
            }
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public bool IsStarted
        {
            get => _isStarted;
            set
            {
                if (SetProperty(ref _isStarted, value))
                {
                    OnPropertyChanged(nameof(CanType));
                    StartCommand.RaiseCanExecuteChanged();
                }
            }
        }

        public bool IsCompleted
        {
            get => _isCompleted;
            set
            {
                if (SetProperty(ref _isCompleted, value))
                {
                    OnPropertyChanged(nameof(CanType));
                    StartCommand.RaiseCanExecuteChanged();
                }
            }
        }

        public bool CanType => IsStarted && !IsCompleted;

        public double Accuracy
        {
            get => _accuracy;
            set => SetProperty(ref _accuracy, value);
        }

        public double Wpm
        {
            get => _wpm;
            set => SetProperty(ref _wpm, value);
        }

        public double ProgressPercentage
        {
            get => _progressPercentage;
            set => SetProperty(ref _progressPercentage, value);
        }

        public int ErrorCount
        {
            get => _errorCount;
            set => SetProperty(ref _errorCount, value);
        }

        public int CorrectCharacters
        {
            get => _correctCharacters;
            set => SetProperty(ref _correctCharacters, value);
        }

        public string ElapsedTime
        {
            get => _elapsedTime;
            set => SetProperty(ref _elapsedTime, value);
        }

        public RelayCommand StartCommand { get; }

        public RelayCommand RestartCommand { get; }

        private void StartPractice()
        {
            if (string.IsNullOrWhiteSpace(TargetText))
            {
                StatusMessage = "There is no passage to practise.";
                return;
            }

            IsStarted = true;

            _stopwatch.Start();

            StatusMessage = "Practice started. Keep typing!";
        }

        // Records newly inserted characters.
        // Deleting characters does not remove previous mistakes.
        private void RecordNewCharacterAttempts(
            string oldText,
            string newText)
        {
            int prefixLength = 0;

            // Find the unchanged beginning.
            while (prefixLength < oldText.Length &&
                   prefixLength < newText.Length &&
                   oldText[prefixLength] == newText[prefixLength])
            {
                prefixLength++;
            }

            int oldSuffixIndex = oldText.Length - 1;
            int newSuffixIndex = newText.Length - 1;

            // Find the unchanged ending.
            while (oldSuffixIndex >= prefixLength &&
                   newSuffixIndex >= prefixLength &&
                   oldText[oldSuffixIndex] == newText[newSuffixIndex])
            {
                oldSuffixIndex--;
                newSuffixIndex--;
            }

            // Determine how many new characters were inserted.
            int insertedCount = newSuffixIndex - prefixLength + 1;

            // Deletions do not count as new attempts.
            if (insertedCount <= 0)
                return;

            for (int i = 0; i < insertedCount; i++)
            {
                int position = prefixLength + i;

                _totalCharacterAttempts++;

                if (position < TargetText.Length &&
                    newText[position] == TargetText[position])
                {
                    CorrectCharacters++;
                }
                else
                {
                    ErrorCount++;
                }
            }
        }


        private void ProcessTyping()
        {
            if (!IsStarted || IsCompleted)
                return;

            UpdateCharacterDisplay();
            CalculateStatistics();

            // Complete when the user reaches the passage length,
            // even if some characters are incorrect.
            if (TypedText.Length >= TargetText.Length)
            {
                _stopwatch.Stop();

                ProgressPercentage = 100;

                // Calculate final statistics using stopped time.
                CalculateStatistics();

                ElapsedTime = _stopwatch.Elapsed.ToString(@"mm\:ss");

                IsCompleted = true;

                StatusMessage = "Excellent! You completed the passage.";

                PracticeCompleted?.Invoke();
            }
        }


        private void UpdateCharacterDisplay()
        {
            Characters.Clear();

            for (int i = 0; i < TargetText.Length; i++)
            {
                Brush characterColor = Brushes.DarkSlateGray;

                if (i < TypedText.Length)
                {
                    characterColor =
                        TypedText[i] == TargetText[i]
                            ? Brushes.ForestGreen
                            : Brushes.Crimson;
                }

                Characters.Add(new TypingCharacterViewModel
                {
                    Character = TargetText[i],
                    Foreground = characterColor,

                    // Cursor appears before the next character.
                    IsCurrent = i == TypedText.Length
                });
            }
        }

        private void CalculateStatistics()
        {
            // Historical mistakes remain counted.
            // CorrectCharacters counts successful character attempts.
            Accuracy = _totalCharacterAttempts == 0
                ? 100
                : (double)CorrectCharacters /
                  _totalCharacterAttempts * 100;

            ProgressPercentage = TargetText.Length == 0
                ? 0
                : Math.Min(
                    (double)TypedText.Length /
                    TargetText.Length * 100,
                    100);

            double elapsedMinutes =
                _stopwatch.Elapsed.TotalMinutes;

            Wpm = elapsedMinutes <= 0
                ? 0
                : CorrectCharacters / 5.0 / elapsedMinutes;
        }

        public void RefreshStatistics()
        {
            if (!IsStarted || IsCompleted)
                return;

            ElapsedTime = _stopwatch.Elapsed.ToString(@"mm\:ss");

            CalculateStatistics();
        }

        private void RestartPractice()
        {
            _stopwatch.Reset();

            // Reset the text without recording deletion attempts.
            _typedText = string.Empty;

            OnPropertyChanged(nameof(TypedText));

            // Reset historical statistics.
            _totalCharacterAttempts = 0;

            IsCompleted = false;
            IsStarted = false;

            Accuracy = 100;
            Wpm = 0;
            ErrorCount = 0;
            CorrectCharacters = 0;
            ProgressPercentage = 0;
            ElapsedTime = "00:00";

            UpdateCharacterDisplay();

            StatusMessage = "Press Start Practice to begin.";

            StartCommand.RaiseCanExecuteChanged();
        }
    }
}
