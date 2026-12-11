using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using TypeLearnDesktopApp.ViewModels;

namespace TypeLearnDesktopApp.Views
{
    public partial class TypingPracticeView : UserControl
    {
        private readonly DispatcherTimer _timer;
        private readonly TypingPracticeViewModel _viewModel;

        public event Action? NewDocumentRequested;

        public TypingPracticeView(string selectedPassage)
        {
            InitializeComponent();

            _viewModel = new TypingPracticeViewModel(selectedPassage);

            DataContext = _viewModel;

            // Listen for passage completion.
            _viewModel.PracticeCompleted += OnPracticeCompleted;

            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };

            _timer.Tick += Timer_Tick;

            Loaded += TypingPracticeView_Loaded;
            Unloaded += TypingPracticeView_Unloaded;
        }

        private void TypingPracticeView_Loaded(
            object sender, RoutedEventArgs e)
        {
            _timer.Start();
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

        private void OnPracticeCompleted()
        {
            _timer.Stop();

            // Refresh the enabled state from CanType.
            TypingInputBox
                .GetBindingExpression(UIElement.IsEnabledProperty)?
                .UpdateTarget();

            // Refresh the final typed text.
            TypingInputBox
                .GetBindingExpression(TextBox.TextProperty)?
                .UpdateTarget();

            Keyboard.ClearFocus();
        }

        private void TypingPracticeView_Unloaded(
            object sender, RoutedEventArgs e)
        {
            _timer.Stop();
        }

        private void NewDocument_Click(
            object sender, RoutedEventArgs e)
        {
            NewDocumentRequested?.Invoke();
        }
    }
}