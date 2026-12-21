
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using TypeLearnDesktopApp.Helpers;
using TypeLearnDesktopApp.Models;
using TypeLearnDesktopApp.Services;

namespace TypeLearnDesktopApp.ViewModels
{
    public class TypingHistoryViewModel : ViewModelBase
    {
        private readonly TypingHistoryService _historyService;
        private readonly int _userId;

        private string _statusMessage = "Loading typing history...";

        public TypingHistoryViewModel(int userId)
        {
            _userId = userId;
            _historyService = new TypingHistoryService();
        }

        public ObservableCollection<TypingSession> Sessions
        {
            get;
        } = new();

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public async Task LoadHistoryAsync()
        {
            try
            {
                var sessions =
                    await _historyService.GetUserSessionsAsync(_userId);

                Sessions.Clear();

                foreach (var session in sessions)
                {
                    Sessions.Add(session);
                }

                StatusMessage = Sessions.Count == 0
                    ? "No typing history available yet."
                    : $"{Sessions.Count} typing sessions found.";
            }
            catch (System.Exception ex)
            {
                StatusMessage =
                    $"Unable to load typing history: {ex.Message}";
            }
        }
    }
}
