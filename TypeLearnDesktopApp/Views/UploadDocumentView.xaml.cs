
using System;
using System.Windows;
using System.Windows.Controls;
using TypeLearnDesktopApp.Services;
using TypeLearnDesktopApp.Services.Interfaces;
using TypeLearnDesktopApp.ViewModels;

namespace TypeLearnDesktopApp.Views
{
    public partial class UploadDocumentView : UserControl
    {
        // Now passes both extracted text and original filename.
        public event Action<string, string>? PassageSelectionRequested;

        public UploadDocumentView()
        {
            InitializeComponent();

            IFilePickerService filePickerService =
                new WpfFilePickerService();

            IDocumentImportService documentImportService =
                new DocumentImportService();

            DataContext = new UploadDocumentViewModel(
                filePickerService,
                documentImportService);
        }

        private void ContinueToPassageSelection_Click(
            object sender, RoutedEventArgs e)
        {
            if (DataContext is UploadDocumentViewModel viewModel &&
                !string.IsNullOrWhiteSpace(viewModel.ExtractedText) &&
                viewModel.SelectedDocument != null)
            {
                PassageSelectionRequested?.Invoke(
                    viewModel.ExtractedText,
                    viewModel.SelectedDocument.FileName);
            }
            else
            {
                MessageBox.Show(
                    "Please select a document and extract its text first.",
                    "No Extracted Text",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }
    }
}
