
using TypeLearnDesktopApp.Helpers;
//using TypeLearnDesktopApp.Helpers;

namespace TypeLearnDesktopApp.ViewModels
{
    public class PassageSelectionViewModel : ViewModelBase
    {
        private string _documentText = string.Empty;
        private string _selectedPassage = string.Empty;
        private string _statusMessage = "Select text from the document to begin.";
        private bool _isSelectionConfirmed;
        public event Action<string>? PassageConfirmed;

        public PassageSelectionViewModel(string extractedText)
        {
            DocumentText = extractedText;

            ConfirmSelectionCommand = new RelayCommand(
                ConfirmSelection,
                () => !string.IsNullOrWhiteSpace(SelectedPassage));
        }

        public string DocumentText
        {
            get => _documentText;
            set => SetProperty(ref _documentText, value);
        }

        public string SelectedPassage
        {
            get => _selectedPassage;
            set
            {
                if (SetProperty(ref _selectedPassage, value))
                {
                    OnPropertyChanged(nameof(SelectedCharacterCount));
                    IsSelectionConfirmed = false;
                    ConfirmSelectionCommand.RaiseCanExecuteChanged();
                }
            }
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public bool IsSelectionConfirmed
        {
            get => _isSelectionConfirmed;
            set => SetProperty(ref _isSelectionConfirmed, value);
        }

        public int SelectedCharacterCount =>
            SelectedPassage.Length;

        public RelayCommand ConfirmSelectionCommand { get; }

        public void UpdateSelectedPassage(string selectedText)
        {
            SelectedPassage = selectedText;

            if (!string.IsNullOrWhiteSpace(selectedText))
            {
                StatusMessage = "Passage selected successfully.";
            }
            else
            {
                StatusMessage = "Select text from the document to begin.";
            }
        }

        private void ConfirmSelection()
        {
            if (string.IsNullOrWhiteSpace(SelectedPassage))
                return;

            SelectedPassage = SelectedPassage.Trim();
            IsSelectionConfirmed = true;

            StatusMessage =
                "Your passage is ready for typing practice.";

            PassageConfirmed?.Invoke(SelectedPassage);
        }
    }
}
