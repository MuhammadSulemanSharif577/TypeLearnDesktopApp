using System;
using System.Windows;
using System.Windows.Threading;
using TypeLearnDesktopApp.ViewModels;

namespace TypeLearnDesktopApp.Views
{
    public partial class TypingPracticeWindow : Window
    {
        private readonly DispatcherTimer _timer;

        public TypingPracticeWindow(string selectedPassage)
        {
            InitializeComponent();

            DataContext =
                new TypingPracticeViewModel(selectedPassage);

            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };

            _timer.Tick += Timer_Tick;

            Loaded += TypingPracticeWindow_Loaded;
            Closed += TypingPracticeWindow_Closed;
        }

        private void TypingPracticeWindow_Loaded(
            object sender, RoutedEventArgs e)
        {
            _timer.Start();
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            if (DataContext is TypingPracticeViewModel viewModel)
            {
                viewModel.RefreshStatistics();
            }
        }

        private void TypingPracticeWindow_Closed(
            object? sender, EventArgs e)
        {
            _timer.Stop();
        }
    }
}