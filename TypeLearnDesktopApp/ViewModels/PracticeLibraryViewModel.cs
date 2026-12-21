
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using TypeLearn.Models;
using TypeLearnDesktopApp.Helpers;
using TypeLearnDesktopApp.Models;
using TypeLearnDesktopApp.Services;

namespace TypeLearnDesktopApp.ViewModels
{
    public class PracticeLibraryViewModel : ViewModelBase
    {
        private readonly PracticeLibraryService _libraryService;
        private readonly ObservableCollection<Passage> _allPassages = new();
        private PracticeCategory? _selectedCategory;
        private string _selectedDifficulty = "All";
        private string _searchText = string.Empty;
        private Passage? _selectedPassage;
        private string _statusMessage = "Loading passages...";

        public ObservableCollection<PracticeCategory> Categories { get; }
            = new();

        public ObservableCollection<Passage> Passages { get; }
            = new();

        public ObservableCollection<string> DifficultyLevels { get; }
            = new()
            {
                "All",
                "Beginner",
                "Intermediate",
                "Advanced"
            };

        public PracticeCategory? SelectedCategory
        {
            get => _selectedCategory;
            set
            {
                if (SetProperty(ref _selectedCategory, value))
                    _ = LoadPassagesAsync();
            }
        }

        public string SelectedDifficulty
        {
            get => _selectedDifficulty;
            set
            {
                if (SetProperty(ref _selectedDifficulty, value))
                    _ = LoadPassagesAsync();
            }
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                if (SetProperty(ref _searchText, value))
                    ApplySearch();
            }
        }

        public Passage? SelectedPassage
        {
            get => _selectedPassage;
            set => SetProperty(ref _selectedPassage, value);
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public PracticeLibraryViewModel()
        {
            _libraryService = new PracticeLibraryService();
        }

        public async Task InitializeAsync()
        {
            try
            {
                StatusMessage = "Loading categories...";

                var categories =
                    await _libraryService.GetCategoriesAsync();

                Categories.Clear();

                foreach (var category in categories)
                    Categories.Add(category);

                await LoadPassagesAsync();

                StatusMessage = $"{Passages.Count} passages available.";
            }
            catch (Exception ex)
            {
                StatusMessage = "Unable to load Practice Library: " + ex.Message;
            }
        }


        public async Task LoadPassagesAsync()
        {
            try
            {
                var passages = await _libraryService.GetPassagesAsync(
                    SelectedCategory?.CategoryId,
                    SelectedDifficulty);

                _allPassages.Clear();

                foreach (var passage in passages)
                    _allPassages.Add(passage);

                ApplySearch();
            }
            catch (Exception ex)
            {
                StatusMessage = "Unable to load passages: " + ex.Message;
            }
        }

        private void ApplySearch()
        {
            var matchingPassages = _allPassages
                .Where(p => string.IsNullOrWhiteSpace(SearchText) ||
                            p.Title.Contains(
                                SearchText,
                                StringComparison.OrdinalIgnoreCase))
                .ToList();

            Passages.Clear();

            foreach (var passage in matchingPassages)
                Passages.Add(passage);

            StatusMessage = Passages.Count == 0
                ? "No passages found."
                : $"{Passages.Count} passages available.";
        }

    }
}
