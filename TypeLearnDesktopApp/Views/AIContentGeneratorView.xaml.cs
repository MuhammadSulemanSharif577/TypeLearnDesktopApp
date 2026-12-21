
using System;
using System.Windows;
using System.Windows.Controls;
using TypeLearnDesktopApp.ViewModels;

namespace TypeLearnDesktopApp.Views
{
    public partial class AIContentGeneratorView : UserControl
    {
        private readonly AIContentGeneratorViewModel _viewModel;

        private readonly int _userId;

        public event Action<string, string, string>?
            StartTypingPracticeRequested;

        public AIContentGeneratorView(int userId)
        {
            InitializeComponent();

            _userId = userId;

            _viewModel = new AIContentGeneratorViewModel();

            DataContext = _viewModel;
        }

        private void StartTypingPractice_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(
                _viewModel.GeneratedPassage))
            {
                MessageBox.Show(
                    "Please generate a passage first.",
                    "AI Content Generator",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                return;
            }

            StartTypingPracticeRequested?.Invoke(
                _viewModel.GeneratedPassage,
                _viewModel.SelectedDomain,
                _viewModel.Topic);
        }
    }
}
