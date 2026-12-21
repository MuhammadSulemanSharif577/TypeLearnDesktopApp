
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
        private int _totalCharacterAttempts;

        private string _elapsedTime = "00:00";

        public TypingPracticeViewModel(string targetText)
        {
            TargetText = targetText ?? string.Empty;

            // Create character objects only once.
            InitializeCharacterDisplay();

            StartCommand = new RelayCommand(
                StartPractice,
                () => !IsStarted && !IsCompleted);

            RestartCommand = new RelayCommand(RestartPractice);
        }

        public ObservableCollection<TypingCharacterViewModel> Characters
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

                string newText = value ?? string.Empty;

                if (_typedText == newText)
                    return;

                // Prevent typing beyond the passage length.
                if (newText.Length > TargetText.Length)
                {
                    newText = newText.Substring(0, TargetText.Length);
                }

                string oldText = _typedText;

                // Record attempts before updating the text.
                RecordNewCharacterAttempts(oldText, newText);

                if (SetProperty(ref _typedText, newText))
                {
                    // Update only characters affected by this change.
                    UpdateCharacterDisplay(oldText, newText);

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

        public int TotalCharacterAttempts => _totalCharacterAttempts;

        public int ElapsedSeconds => (int)_stopwatch.Elapsed.TotalSeconds;

        public RelayCommand StartCommand { get; }

        public RelayCommand RestartCommand { get; }


        // --------------------------------------------------
        // INITIAL CHARACTER CREATION
        // --------------------------------------------------

        private void InitializeCharacterDisplay()
        {
            Characters.Clear();

            for (int i = 0; i < TargetText.Length; i++)
            {
                Characters.Add(new TypingCharacterViewModel
                {
                    Character = TargetText[i],
                    Foreground = Brushes.DarkSlateGray,
                    IsCurrent = i == 0
                });
            }
        }


        // --------------------------------------------------
        // INCREMENTAL CHARACTER DISPLAY UPDATE
        // --------------------------------------------------

        private void UpdateCharacterDisplay(
            string oldText,
            string newText)
        {
            int prefixLength = 0;

            // Find unchanged beginning.
            while (prefixLength < oldText.Length &&
                   prefixLength < newText.Length &&
                   oldText[prefixLength] == newText[prefixLength])
            {
                prefixLength++;
            }

            int oldSuffixIndex = oldText.Length - 1;
            int newSuffixIndex = newText.Length - 1;

            // Find unchanged ending.
            while (oldSuffixIndex >= prefixLength &&
                   newSuffixIndex >= prefixLength &&
                   oldText[oldSuffixIndex] == newText[newSuffixIndex])
            {
                oldSuffixIndex--;
                newSuffixIndex--;
            }

            int updateEnd = Math.Max(
                oldSuffixIndex + 1,
                newSuffixIndex + 1);

            // Update only the changed characters.
            for (int i = prefixLength;
                 i < updateEnd && i < Characters.Count;
                 i++)
            {
                UpdateCharacterAt(i);
            }

            // Remove the old cursor position.
            if (oldText.Length < Characters.Count)
            {
                UpdateCharacterAt(oldText.Length);
            }

            // Set the new cursor position.
            if (newText.Length < Characters.Count)
            {
                UpdateCharacterAt(newText.Length);
            }
        }


        private void UpdateCharacterAt(int index)
        {
            if (index < 0 || index >= Characters.Count)
                return;

            var character = Characters[index];

            // Update character color.
            if (index < TypedText.Length)
            {
                character.Foreground =
                    TypedText[index] == TargetText[index]
                        ? Brushes.ForestGreen
                        : Brushes.Crimson;
            }
            else
            {
                character.Foreground = Brushes.DarkSlateGray;
            }

            // Update cursor position.
            character.IsCurrent = index == TypedText.Length;
        }


        // --------------------------------------------------
        // START PRACTICE
        // --------------------------------------------------

        public void StartPractice()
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


        // --------------------------------------------------
        // CHARACTER ATTEMPT TRACKING
        // --------------------------------------------------

        private void RecordNewCharacterAttempts(
            string oldText,
            string newText)
        {
            int prefixLength = 0;

            while (prefixLength < oldText.Length &&
                   prefixLength < newText.Length &&
                   oldText[prefixLength] == newText[prefixLength])
            {
                prefixLength++;
            }

            int oldSuffixIndex = oldText.Length - 1;
            int newSuffixIndex = newText.Length - 1;

            while (oldSuffixIndex >= prefixLength &&
                   newSuffixIndex >= prefixLength &&
                   oldText[oldSuffixIndex] == newText[newSuffixIndex])
            {
                oldSuffixIndex--;
                newSuffixIndex--;
            }

            int insertedCount =
                newSuffixIndex - prefixLength + 1;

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


        // --------------------------------------------------
        // PROCESS TYPING
        // --------------------------------------------------

        private void ProcessTyping()
        {
            if (!IsStarted || IsCompleted)
                return;

            CalculateStatistics();

            // Complete when the user reaches the passage length.
            if (TypedText.Length >= TargetText.Length)
            {
                _stopwatch.Stop();

                ProgressPercentage = 100;

                CalculateStatistics();

                ElapsedTime = _stopwatch.Elapsed.ToString(@"mm\:ss");

                IsCompleted = true;

                StatusMessage =
                    "Excellent! You completed the passage.";

                PracticeCompleted?.Invoke();
            }
        }


        // --------------------------------------------------
        // STATISTICS
        // --------------------------------------------------

        private void CalculateStatistics()
        {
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

            ElapsedTime =
                _stopwatch.Elapsed.ToString(@"mm\:ss");

            CalculateStatistics();
        }


        // --------------------------------------------------
        // RESTART PRACTICE
        // --------------------------------------------------

        public void RestartPractice()
        {
            _stopwatch.Reset();

            string oldText = _typedText;

            _typedText = string.Empty;

            OnPropertyChanged(nameof(TypedText));

            _totalCharacterAttempts = 0;

            IsCompleted = false;
            IsStarted = false;

            Accuracy = 100;
            Wpm = 0;
            ErrorCount = 0;
            CorrectCharacters = 0;
            ProgressPercentage = 0;
            ElapsedTime = "00:00";

            // Reset existing character objects instead of recreating them.
            UpdateCharacterDisplay(oldText, string.Empty);

            StatusMessage = "Press Start Practice to begin.";

            StartCommand.RaiseCanExecuteChanged();
        }
    }
}
