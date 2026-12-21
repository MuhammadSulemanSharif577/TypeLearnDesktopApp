
using System;
using System.Windows;
using System.Windows.Controls;
using TypeLearn.Models;
using TypeLearnDesktopApp.Models;
using TypeLearnDesktopApp.ViewModels;

namespace TypeLearnDesktopApp.Views
{
    public partial class PracticeLibraryView : UserControl
    {
        private readonly PracticeLibraryViewModel _viewModel;

        public event Action<Passage>? PassageSelected;

        public PracticeLibraryView()
        {
            InitializeComponent();

            _viewModel = new PracticeLibraryViewModel();
            DataContext = _viewModel;

            Loaded += PracticeLibraryView_Loaded;
        }

        private async void PracticeLibraryView_Loaded(
            object sender, RoutedEventArgs e)
        {
            Loaded -= PracticeLibraryView_Loaded;

            await _viewModel.InitializeAsync();
        }

        private void StartPractice_Click(
            object sender, RoutedEventArgs e)
        {
            if (sender is Button button &&
                button.Tag is Passage passage)
            {
                PassageSelected?.Invoke(passage);
            }
        }
    }
}
