
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using TypeLearn.Models;
using TypeLearnDesktopApp.Data;
using TypeLearnDesktopApp.Models;
using TypeLearnDesktopApp.Services;
using TypeLearnDesktopApp.Views;
using System;
using System.Windows.Threading;
namespace TypeLearnDesktopApp
{
    public partial class DashboardWindow : Window
    {
        private readonly User currentUser;


        private readonly DispatcherTimer _sessionTimer = new();

        private DateTime _lastActivityUtc = DateTime.UtcNow;

        private int _sessionTimeoutMinutes = 15;

        private bool _isLoggingOut = false;
        private readonly Stack<UserControl> _navigationHistory = new();

        private DashboardView? _dashboardView;

        public DashboardWindow(User user)
        {
            InitializeComponent();

            currentUser = user;

            SetActiveNavigationButton(HomeNavButton);

            UserNameText.Text = currentUser.FullName;
            UserEmailText.Text = currentUser.Email;

            _sessionTimeoutMinutes =
                currentUser.SessionTimeoutMinutes > 0
                ? currentUser.SessionTimeoutMinutes
                : 15;

            PreviewMouseMove += ResetSessionActivity;
            PreviewMouseDown += ResetSessionActivity;
            PreviewKeyDown += ResetSessionActivity;

            _sessionTimer.Interval = TimeSpan.FromSeconds(1);
            _sessionTimer.Tick += SessionTimer_Tick;
            _sessionTimer.Start();

            Loaded += DashboardWindow_Loaded;

            ShowDashboard();
        }




        private void Settings_Click(
    object sender, RoutedEventArgs e)
        {
            SetActiveNavigationButton(SettingsNavButton);

            var settingsView = new SettingsView(currentUser);

            settingsView.TimeoutChanged += minutes =>
            {
                _sessionTimeoutMinutes = minutes;

                // Restart the inactivity period after changing settings.
                _lastActivityUtc = DateTime.UtcNow;
            };

            NavigateTo(settingsView);
        }




        private void ResetSessionActivity(
    object sender, RoutedEventArgs e)
        {
            _lastActivityUtc = DateTime.UtcNow;
        }

        private void SessionTimer_Tick(
            object? sender, EventArgs e)
        {
            TimeSpan inactiveTime =
                DateTime.UtcNow - _lastActivityUtc;

            if (inactiveTime.TotalMinutes >= _sessionTimeoutMinutes)
            {
                LogoutUser();
            }
        }

        private void LogoutUser()
        {
            if (_isLoggingOut)
                return;

            _isLoggingOut = true;

            _sessionTimer.Stop();

            SignInWindow signInWindow = new SignInWindow();

            signInWindow.Show();

            Close();
        }


        private void PracticeLibrary_Click(object sender, RoutedEventArgs e)
        {
            SetActiveNavigationButton(PracticeLibraryNavButton);
            NavigateToPracticeLibrary();
        }



        private void NavigateToAITypingPractice(
            string generatedPassage,
            string domain,
            string topic)
        {
            var typingView = new TypingPracticeView(
                generatedPassage,
                currentUser.UserId,
                "AI",
                domain,
                topic,
                null);

            typingView.NewDocumentRequested += ReturnToUploadDocument;

            NavigateTo(typingView);
        }


        private void SetActiveNavigationButton(Button activeButton)
        {
            // Search for resources from the button's location
            Style normalStyle =
                (Style)activeButton.FindResource("SidebarButtonStyle");

            Style activeStyle =
                (Style)activeButton.FindResource("ActiveSidebarButtonStyle");

            Button[] navigationButtons =
            {
        HomeNavButton,
        PracticeLibraryNavButton,
        AINavButton,
        MyDocumentsNavButton,
        TypingHistoryNavButton,
        SettingsNavButton
    };

            // Reset all buttons
            foreach (Button button in navigationButtons)
            {
                button.Style = normalStyle;
            }

            // Keep selected button dark purple
            activeButton.Style = activeStyle;
        }


        private void NavigateToAIContentGenerator()
        {
            var aiView = new AIContentGeneratorView(currentUser.UserId);

            aiView.StartTypingPracticeRequested +=
                NavigateToAITypingPractice;

            NavigateTo(aiView);
        }



        private void AIContentGenerator_Click(
    object sender,
    RoutedEventArgs e)
        {
            SetActiveNavigationButton(AINavButton);
            NavigateToAIContentGenerator();
        }

        private void MyDocuments_Click(object sender, RoutedEventArgs e)
        {
            SetActiveNavigationButton(MyDocumentsNavButton);
            NavigateToUploadDocument();
        }



        private void TypingHistory_Click(
    object sender, RoutedEventArgs e)
        {

            SetActiveNavigationButton(TypingHistoryNavButton);
            NavigateToTypingHistory();
        }

        private void NavigateToTypingHistory()
        {
            var historyView = new TypingHistoryView(currentUser.UserId);

            historyView.SessionSelected += NavigateToSessionDetails;

            NavigateTo(historyView);
        }



        private void NavigateToSessionDetails(TypingSession session)
        {
            var detailView = new TypingSessionDetailView(session);

            detailView.PracticeAgainRequested += ReplayTypingSession;

            NavigateTo(detailView);
        }

        private void ReplayTypingSession(TypingSession session)
        {
            var typingView = new TypingPracticeView(
                session.PassageText,
                currentUser.UserId,
                session.SourceType,
                session.SourceName,
                session.PassageTitle,
                session.PassageId);

            typingView.CancelRequested +=
                () => BackButton_Click(this, new RoutedEventArgs());

            typingView.NewDocumentRequested += ReturnToUploadDocument;

            NavigateTo(typingView);
        }


        private async void DashboardWindow_Loaded(
    object sender, RoutedEventArgs e)
        {
            try
            {
                using var context = new AppDbContext();

                var seedService = new PracticeLibrarySeedService();

                await seedService.SeedAsync(context);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to initialize the Practice Library.\n\n" + ex.Message,
                    "Practice Library Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }



        private void NavigateToPracticeLibrary()
        {
            var libraryView = new PracticeLibraryView();

            libraryView.PassageSelected += NavigateToLibraryTypingPractice;

            NavigateTo(libraryView);
        }


        private void NavigateToLibraryTypingPractice(Passage passage)
        {
            var typingView = new TypingPracticeView(
                passage.Content,
                currentUser.UserId,
                "Library",
                passage.Category?.CategoryName ?? "Practice Library",
                passage.Title,
                passage.PassageId);

            typingView.CancelRequested +=
    () => BackButton_Click(this, new RoutedEventArgs());

            typingView.NewDocumentRequested += ReturnToUploadDocument;

            NavigateTo(typingView);
        }


        // Displays the main dashboard.
        private void ShowDashboard()
        {
            _dashboardView = new DashboardView();

            _dashboardView.UploadDocumentRequested +=
                NavigateToUploadDocument;

            _dashboardView.PracticeLibraryRequested += NavigateToPracticeLibrary;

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



        private void NavigateToTypingPractice(
       string selectedPassage,
       string fileName)
        {
            var typingView = new TypingPracticeView(
                selectedPassage,
                currentUser.UserId,
                "UploadedDocument",
                fileName,
                "Selected Passage",
                null);

            typingView.NewDocumentRequested += ReturnToUploadDocument;

            NavigateTo(typingView);
        }


        private void NavigateToPassageSelection(
    string extractedText,
    string fileName)
        {
            var passageView = new PassageSelectionView(extractedText);

            passageView.PassageConfirmed += selectedPassage =>
            {
                NavigateToTypingPractice(selectedPassage, fileName);
            };

            NavigateTo(passageView);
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
            SetActiveNavigationButton(HomeNavButton);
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
