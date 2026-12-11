
using System.Windows;
using System.Windows.Controls;
using System;
namespace TypeLearnDesktopApp.Views
{
    public partial class DashboardView : UserControl
    {
        public event Action? UploadDocumentRequested;

        public DashboardView()
        {
            InitializeComponent();
        }

        private void UploadDocument_Click(object sender, RoutedEventArgs e)
        {
            UploadDocumentRequested?.Invoke();
        }
    }
}
