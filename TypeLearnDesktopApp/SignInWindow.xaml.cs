
using System;
using System.Windows;
using TypeLearnDesktopApp.Services;

namespace TypeLearnDesktopApp
{
    public partial class SignInWindow : Window
    {
        private readonly AuthService authService =
            new AuthService();

        public SignInWindow()
        {
            InitializeComponent();
        }

        private async void SignIn_Click(
            object sender, RoutedEventArgs e)
        {
            string email = EmailBox.Text.Trim();
            string password = PasswordBox.Password;

            if (email == "" || password == "")
            {
                MessageText.Text =
                    "Please enter your email and password.";
                return;
            }

            try
            {
                var user = await authService.LoginUser(
                    email, password);

                if (user == null)
                {
                    MessageText.Text =
                        "Invalid email or password.";
                    return;
                }

                DashboardWindow dashboard =
                    new DashboardWindow(user);

                dashboard.Show();

                this.Close();
            }
            catch (Exception)
            {
                MessageText.Text =
                    "Unable to connect to the database.";
            }
        }

        private void OpenSignUp_Click(
            object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            SignUpWindow signup = new SignUpWindow();

            signup.Show();

            this.Close();
        }
    }
}
