using System.Windows;
using TypeLearnDesktopApp.Services;
using TypeLearnDesktopApp.Services.Interfaces;
using TypeLearnDesktopApp.ViewModels;

//using TypeLearnDesktopApp.Services.Interfaces;


namespace TypeLearnDesktopApp.Views
{
    public partial class UploadDocumentWindow : Window
    {
        public UploadDocumentWindow()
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
    object sender,
    RoutedEventArgs e)
        {
            if (DataContext is not UploadDocumentViewModel viewModel)
                return;

            if (string.IsNullOrWhiteSpace(viewModel.ExtractedText))
            {
                MessageBox.Show(
                    "Please extract the document text first.",
                    "No Extracted Text",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            PassageSelectionWindow passageWindow =
                new PassageSelectionWindow(viewModel.ExtractedText);

            passageWindow.Owner = this;
            passageWindow.ShowDialog();
        }
    }
}