
using System;
using System.IO;
using System.Threading.Tasks;
using TypeLearnDesktopApp.Helpers;
using TypeLearnDesktopApp.Models;
using TypeLearnDesktopApp.Services.Interfaces;

namespace TypeLearnDesktopApp.ViewModels
{
    public class UploadDocumentViewModel : ViewModelBase
    {
        private readonly IFilePickerService _filePickerService;
        private readonly IDocumentImportService _documentImportService;

        private DocumentInfo? _selectedDocument;
        private string _statusMessage = "Select a TXT document to get started.";
        private string _extractedText = string.Empty;
        private bool _isBusy;

        public UploadDocumentViewModel(
            IFilePickerService filePickerService,
            IDocumentImportService documentImportService)
        {
            _filePickerService = filePickerService;
            _documentImportService = documentImportService;

            BrowseCommand = new RelayCommand(
                BrowseDocument,
                () => !IsBusy);

            ExtractCommand = new RelayCommand(
                async () => await ExtractDocumentAsync(),
                () => SelectedDocument != null && !IsBusy);

            ClearCommand = new RelayCommand(
                ClearDocument,
                () => SelectedDocument != null && !IsBusy);
        }

        public RelayCommand BrowseCommand { get; }

        public RelayCommand ExtractCommand { get; }

        public RelayCommand ClearCommand { get; }

        public DocumentInfo? SelectedDocument
        {
            get => _selectedDocument;
            set
            {
                if (SetProperty(ref _selectedDocument, value))
                {
                    OnPropertyChanged(nameof(FileName));
                    OnPropertyChanged(nameof(FileSizeText));

                    ExtractCommand.RaiseCanExecuteChanged();
                    ClearCommand.RaiseCanExecuteChanged();
                }
            }
        }

        public string FileName =>
            SelectedDocument?.FileName ?? "No document selected";

        public string FileSizeText =>
            SelectedDocument == null
                ? string.Empty
                : $"{SelectedDocument.FileSize / 1024.0:F2} KB";

        public string ExtractedText
        {
            get => _extractedText;
            set => SetProperty(ref _extractedText, value);
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public bool IsBusy
        {
            get => _isBusy;
            set
            {
                if (SetProperty(ref _isBusy, value))
                {
                    BrowseCommand.RaiseCanExecuteChanged();
                    ExtractCommand.RaiseCanExecuteChanged();
                    ClearCommand.RaiseCanExecuteChanged();
                }
            }
        }

        private void BrowseDocument()
        {
            try
            {
                string? filePath = _filePickerService.SelectDocument();

                // User cancelled the dialog.
                if (string.IsNullOrWhiteSpace(filePath))
                    return;

                FileInfo fileInfo = new FileInfo(filePath);

                SelectedDocument = new DocumentInfo
                {
                    FileName = fileInfo.Name,
                    FilePath = fileInfo.FullName,
                    FileExtension = fileInfo.Extension,
                    FileSize = fileInfo.Length
                };

                ExtractedText = string.Empty;

                StatusMessage =
                    "Document selected successfully. Click Extract Text to continue.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Unable to select document: {ex.Message}";
            }
        }

        private async Task ExtractDocumentAsync()
        {
            if (SelectedDocument == null)
                return;

            try
            {
                IsBusy = true;

                StatusMessage = "Extracting document text...";

                string text = await _documentImportService.ExtractTextAsync(
                    SelectedDocument.FilePath);

                SelectedDocument.ExtractedText = text;

                ExtractedText = text;

                OnPropertyChanged(nameof(SelectedDocument));

                StatusMessage =
                    $"Extraction successful! {text.Length:N0} characters extracted.";
            }
            catch (Exception ex)
            {
                ExtractedText = string.Empty;

                StatusMessage = $"Extraction failed: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void ClearDocument()
        {
            SelectedDocument = null;
            ExtractedText = string.Empty;

            StatusMessage = "Select a TXT document to get started.";
        }
    }
}
