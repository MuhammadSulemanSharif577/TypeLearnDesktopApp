
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using TypeLearnDesktopApp.ViewModels;
using TypeLearnDesktopApp.Models;
using TypeLearnDesktopApp.Services;
namespace TypeLearnDesktopApp.Views
{
    public partial class TypingPracticeView : UserControl
    {
        private readonly DispatcherTimer _timer;
        private readonly TypingPracticeViewModel _viewModel;

        public event Action? NewDocumentRequested;

        public event Action? CancelRequested;
        private readonly int _userId;
        private readonly string _sourceType;
        private readonly string _sourceName;
        private readonly string _passageTitle;
        private readonly int? _passageId;

        private bool _sessionSaved;

        private readonly TypingHistoryService _historyService = new();



        public TypingPracticeView(
      string selectedPassage,
      int userId,
      string sourceType,
      string sourceName,
      string passageTitle,
      int? passageId = null)
        {
            InitializeComponent();

            _userId = userId;
            _sourceType = sourceType;
            _sourceName = sourceName;
            _passageTitle = passageTitle;
            _passageId = passageId;

            _viewModel = new TypingPracticeViewModel(selectedPassage);
            DataContext = _viewModel;

            _viewModel.PracticeCompleted += ViewModel_PracticeCompleted;

            Focusable = true;

            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };

            _timer.Tick += Timer_Tick;

            Loaded += TypingPracticeView_Loaded;
            Unloaded += TypingPracticeView_Unloaded;
        }




        private async void ViewModel_PracticeCompleted()
        {
            if (_sessionSaved)
                return;

            _sessionSaved = true;

            try
            {
                var session = new TypingSession
                {
                    UserId = _userId,
                    SourceType = _sourceType,
                    SourceName = _sourceName,
                    PassageTitle = _passageTitle,
                    PassageId = _passageId,

                    PassageText = _viewModel.TargetText,
                    Wpm = _viewModel.Wpm,
                    Accuracy = _viewModel.Accuracy,
                    ErrorCount = _viewModel.ErrorCount,
                    CorrectCharacters = _viewModel.CorrectCharacters,
                    TotalCharacters = _viewModel.TotalCharacterAttempts,
                    DurationSeconds = _viewModel.ElapsedSeconds,

                    CompletionStatus = "Completed",
                    CompletedAt = DateTime.UtcNow
                };

                await _historyService.SaveSessionAsync(session);
            }
            catch (Exception ex)
            {
                _sessionSaved = false;

                MessageBox.Show(
                    "Your typing session could not be saved.\n\n" + ex.Message,
                    "Typing History Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }



        private void TypingPracticeView_Loaded(
            object sender, RoutedEventArgs e)
        {
            FocusTypingPage();
            _timer.Start();
        }

        private void FocusTypingPage()
        {
            Dispatcher.BeginInvoke(
                new Action(() =>
                {
                    Focusable = true;
                    Keyboard.Focus(this);
                }),
                DispatcherPriority.Input);
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            if (_viewModel.IsCompleted)
            {
                _timer.Stop();
                return;
            }

            _viewModel.RefreshStatistics();
        }

        private void TypingPracticeView_Unloaded(
            object sender, RoutedEventArgs e)
        {
            _timer.Stop();
        }

        private void TypingPracticeView_PreviewKeyDown(
            object sender, KeyEventArgs e)
        {
            if (_viewModel.IsCompleted)
            {
                e.Handled = true;
                return;
            }

            // Press Space to start practice.
            if (!_viewModel.IsStarted)
            {
                if (e.Key == Key.Space)
                {
                    _viewModel.StartPractice();
                    e.Handled = true;
                }

                return;
            }

            // Backspace removes the previous character.
            if (e.Key == Key.Back)
            {
                if (_viewModel.TypedText.Length > 0)
                {
                    _viewModel.TypedText =
                        _viewModel.TypedText.Substring(
                            0,
                            _viewModel.TypedText.Length - 1);
                    ScrollCurrentCharacterIntoView();
                }

                e.Handled = true;
                return;
            }

            // Handle spaces while typing.
            if (e.Key == Key.Space)
            {
                AddTypedText(" ");
                e.Handled = true;
            }
        }

        private void TypingPracticeView_PreviewTextInput(
            object sender, TextCompositionEventArgs e)
        {
            if (!_viewModel.IsStarted ||
                _viewModel.IsCompleted)
            {
                e.Handled = true;
                return;
            }

            AddTypedText(e.Text);
            e.Handled = true;
        }

        private void AddTypedText(string text)
        {
            if (string.IsNullOrEmpty(text))
                return;

            if (_viewModel.TypedText.Length >=
                _viewModel.TargetText.Length)
                return;

            int remaining =
                _viewModel.TargetText.Length -
                _viewModel.TypedText.Length;

            if (text.Length > remaining)
            {
                text = text.Substring(0, remaining);
            }

            _viewModel.TypedText += text;
            ScrollCurrentCharacterIntoView();
        }

        // Return keyboard focus after clicking Start Practice.
        private void StartPractice_Click(
            object sender, RoutedEventArgs e)
        {
            FocusTypingPage();
        }

        // Return keyboard focus after clicking Restart.
        private void RestartPractice_Click(
     object sender, RoutedEventArgs e)
        {
            // A restarted attempt must be allowed to save a new record.
            _sessionSaved = false;

            _timer.Stop();

            _viewModel.RestartPractice();

            FocusTypingPage();
        }

        private void NewDocument_Click(
            object sender, RoutedEventArgs e)
        {
            NewDocumentRequested?.Invoke();
        }


        private void CancelPractice_Click(
    object sender, RoutedEventArgs e)
        {
            _timer.Stop();

            CancelRequested?.Invoke();
        }

        private void ScrollCurrentCharacterIntoView()
        {
            Dispatcher.BeginInvoke(
                new Action(() =>
                {
                    TargetPassageItemsControl.UpdateLayout();

                    for (int i = 0; i < TargetPassageItemsControl.Items.Count; i++)
                    {
                        if (TargetPassageItemsControl.Items[i]
                            is not TypingCharacterViewModel character)
                        {
                            continue;
                        }

                        if (!character.IsCurrent)
                            continue;

                        var container =
                            TargetPassageItemsControl.ItemContainerGenerator
                            .ContainerFromIndex(i) as FrameworkElement;

                        if (container == null)
                            return;

                        Rect bounds = container.TransformToAncestor(
                            TargetPassageScrollViewer).TransformBounds(
                            new Rect(container.RenderSize));

                        double offset = TargetPassageScrollViewer.VerticalOffset;
                        double viewportHeight =
                            TargetPassageScrollViewer.ViewportHeight;

                        if (bounds.Bottom > viewportHeight)
                        {
                            TargetPassageScrollViewer.ScrollToVerticalOffset(
                                offset + bounds.Bottom - viewportHeight + 15);
                        }
                        else if (bounds.Top < 0)
                        {
                            TargetPassageScrollViewer.ScrollToVerticalOffset(
                                offset + bounds.Top - 15);
                        }

                        break;
                    }
                }),
                DispatcherPriority.Loaded);
        }
    }
}
