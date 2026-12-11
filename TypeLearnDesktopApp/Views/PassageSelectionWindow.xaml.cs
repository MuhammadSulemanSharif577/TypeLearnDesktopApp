
using System.Windows;
using System.Windows.Controls;
using TypeLearnDesktopApp.ViewModels;

namespace TypeLearnDesktopApp.Views
{
    public partial class PassageSelectionWindow : Window
    {
        public PassageSelectionWindow(string extractedText)
        {
            InitializeComponent();

            var viewModel =
                new PassageSelectionViewModel(extractedText);

            DataContext = viewModel;

            viewModel.PassageConfirmed += OpenTypingPractice;
        }

        // Handles text selection in the document preview.
        private void PreviewTextBox_SelectionChanged(
            object sender, RoutedEventArgs e)
        {
            if (DataContext is PassageSelectionViewModel viewModel &&
                sender is TextBox textBox)
            {
                viewModel.UpdateSelectedPassage(
                    textBox.SelectedText);
            }
        }

        // Opens typing practice after the user confirms a passage.
        private void OpenTypingPractice(string passage)
        {
            TypingPracticeWindow typingWindow =
                new TypingPracticeWindow(passage);

            typingWindow.Owner = this;
            typingWindow.ShowDialog();
        }
    }
}
