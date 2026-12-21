
using System.Windows;
using System.Windows.Controls;
using System;
namespace TypeLearnDesktopApp.Views
{
    public partial class DashboardView : UserControl
    {
        public event Action? UploadDocumentRequested;
        public event Action? PracticeLibraryRequested;
        public DashboardView()
        {
            InitializeComponent();
        }

        private void UploadDocument_Click(object sender, RoutedEventArgs e)
        {
            UploadDocumentRequested?.Invoke();
        }


        private void PracticeLibrary_Click(
    object sender, RoutedEventArgs e)
        {
            PracticeLibraryRequested?.Invoke();
        }
    }
}
