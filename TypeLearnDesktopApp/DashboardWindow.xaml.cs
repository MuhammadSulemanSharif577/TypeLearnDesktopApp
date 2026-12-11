
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using TypeLearnDesktopApp.Models;
using TypeLearnDesktopApp.Views;

namespace TypeLearnDesktopApp
{
    public partial class DashboardWindow : Window
    {
        private readonly User currentUser;

        private readonly Stack<UserControl> _navigationHistory = new();

        private DashboardView? _dashboardView;

        public DashboardWindow(User user)
        {
            InitializeComponent();

            currentUser = user;

            UserNameText.Text = currentUser.FullName;
            UserEmailText.Text = currentUser.Email;

            ShowDashboard();
        }

        // Displays the main dashboard.
        private void ShowDashboard()
        {
            _dashboardView = new DashboardView();

            _dashboardView.UploadDocumentRequested +=
                NavigateToUploadDocument;

            MainContentHost.Content = _dashboardView;

            _navigationHistory.Clear();

            BackButton.IsEnabled = false;
        }

        // Navigates to the document import view.
        private void NavigateToUploadDocument()
        {
            var uploadView = new UploadDocumentView();

            uploadView.PassageSelectionRequested +=
                NavigateToPassageSelection;

            NavigateTo(uploadView);
        }


        private void NavigateToPassageSelection(string extractedText)
        {
            var passageView = new PassageSelectionView(extractedText);

            passageView.PassageConfirmed += NavigateToTypingPractice;

            NavigateTo(passageView);
        }

        private void NavigateToTypingPractice(string selectedPassage)
        {
            var typingView = new TypingPracticeView(selectedPassage);

            typingView.NewDocumentRequested += ReturnToUploadDocument;

            NavigateTo(typingView);
        }


        // Navigates to another view and stores the previous view.
        private void NavigateTo(UserControl view)
        {
            if (MainContentHost.Content is UserControl currentView)
            {
                _navigationHistory.Push(currentView);
            }

            MainContentHost.Content = view;

            BackButton.IsEnabled =
                _navigationHistory.Count > 0;
        }

        // Returns to the previous view.
        private void BackButton_Click(
            object sender, RoutedEventArgs e)
        {
            if (_navigationHistory.Count == 0)
                return;

            MainContentHost.Content =
                _navigationHistory.Pop();

            BackButton.IsEnabled =
                _navigationHistory.Count > 0;
        }

        // Returns to the dashboard home screen.
        private void HomeButton_Click(
            object sender, RoutedEventArgs e)
        {
            ShowDashboard();
        }


        private void ReturnToUploadDocument()
        {
            while (_navigationHistory.Count > 0)
            {
                UserControl previousView = _navigationHistory.Pop();

                if (previousView is UploadDocumentView)
                {
                    MainContentHost.Content = previousView;

                    BackButton.IsEnabled =
                        _navigationHistory.Count > 0;

                    return;
                }
            }

            // Fallback if no previous Upload Document screen exists.
            NavigateToUploadDocument();
        }
    }
}
