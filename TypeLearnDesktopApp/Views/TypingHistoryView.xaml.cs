
using System;
using System.Windows;
using System.Windows.Controls;
using TypeLearnDesktopApp.Models;
using TypeLearnDesktopApp.ViewModels;

namespace TypeLearnDesktopApp.Views
{
    public partial class TypingHistoryView : UserControl
    {
        private readonly TypingHistoryViewModel _viewModel;

        public event Action<TypingSession>? SessionSelected;

        public TypingHistoryView(int userId)
        {
            InitializeComponent();

            _viewModel = new TypingHistoryViewModel(userId);
            DataContext = _viewModel;

            Loaded += TypingHistoryView_Loaded;
        }

        private async void TypingHistoryView_Loaded(
            object sender,
            RoutedEventArgs e)
        {
            await _viewModel.LoadHistoryAsync();
        }

        private void Session_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (sender is Button button &&
                button.CommandParameter is TypingSession session)
            {
                SessionSelected?.Invoke(session);
            }
            else
            {
                MessageBox.Show(
                    "Unable to identify the selected typing session.",
                    "History Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }
    }
}
