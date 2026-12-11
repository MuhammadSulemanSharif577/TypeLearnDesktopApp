
using System;
using System.Windows.Controls;
using TypeLearnDesktopApp.ViewModels;

namespace TypeLearnDesktopApp.Views
{
    public partial class PassageSelectionView : UserControl
    {
        public event Action<string>? PassageConfirmed;

        public PassageSelectionView(string extractedText)
        {
            InitializeComponent();

            var viewModel =
                new PassageSelectionViewModel(extractedText);

            DataContext = viewModel;

            viewModel.PassageConfirmed += passage =>
            {
                PassageConfirmed?.Invoke(passage);
            };
        }

        private void PreviewTextBox_SelectionChanged(
            object sender, System.Windows.RoutedEventArgs e)
        {
            if (DataContext is PassageSelectionViewModel viewModel &&
                sender is TextBox textBox)
            {
                viewModel.UpdateSelectedPassage(
                    textBox.SelectedText);
            }
        }
    }
}
