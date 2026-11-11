
using System.Windows;
using TypeLearn.Models;

namespace TypeLearn
{
    public partial class DashboardWindow : Window
    {
        private readonly User currentUser;

        public DashboardWindow(User user)
        {
            InitializeComponent();

            currentUser = user;

            WelcomeText.Text =
                "Welcome, " + currentUser.FullName + "!";

            UserNameText.Text =
                currentUser.FullName;

            UserEmailText.Text =
                currentUser.Email;
        }

        private void ExploreLessons_Click(
            object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Built-in Lessons module will open here.");
        }

        private void UploadDocument_Click(
            object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Document Upload module will open here.");
        }
    }
}
