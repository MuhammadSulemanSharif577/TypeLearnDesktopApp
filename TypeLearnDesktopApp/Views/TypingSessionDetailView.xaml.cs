
using System;
using System.Windows;
using System.Windows.Controls;
using TypeLearnDesktopApp.Models;

namespace TypeLearnDesktopApp.Views
{
    public partial class TypingSessionDetailView : UserControl
    {
        private readonly TypingSession _session;

        public event Action<TypingSession>? PracticeAgainRequested;

        public TypingSessionDetailView(TypingSession session)
        {
            InitializeComponent();

            _session = session;

            DataContext = _session;
        }

        private void PracticeAgain_Click(
            object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_session.PassageText))
            {
                MessageBox.Show(
                    "The original passage is not available for this older session.",
                    "Passage Unavailable",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                return;
            }

            PracticeAgainRequested?.Invoke(_session);
        }
    }
}
