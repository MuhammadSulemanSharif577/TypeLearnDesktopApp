
using System;
using System.Windows;
using TypeLearnDesktopApp.Services;

namespace TypeLearnDesktopApp
{
    public partial class SignUpWindow : Window
    {
        private readonly AuthService authService =
            new AuthService();

        public SignUpWindow()
        {
            InitializeComponent();
        }

        private async void SignUp_Click(
            object sender, RoutedEventArgs e)
        {
            string name = NameBox.Text.Trim();
            string email = EmailBox.Text.Trim();
            string password = PasswordBox.Password;
            string confirm = ConfirmPasswordBox.Password;

            if (name == "" || email == "" ||
                password == "" || confirm == "")
            {
                MessageText.Text =
                    "Please fill in all fields.";
                return;
            }

            if (!email.Contains("@"))
            {
                MessageText.Text =
                    "Please enter a valid email.";
                return;
            }

            if (password.Length < 8)
            {
                MessageText.Text =
                    "Password must contain at least 8 characters.";
                return;
            }

            if (password != confirm)
            {
                MessageText.Text =
                    "Passwords do not match.";
                return;
            }

            try
            {
                bool registered =
                    await authService.RegisterUser(
                        name, email, password);

                if (registered)
                {
                    MessageBox.Show(
                        "Account created successfully!",
                        "TypeLearn",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    SignInWindow login =
                        new SignInWindow();

                    login.Show();

                    this.Close();
                }
                else
                {
                    MessageText.Text =
                        "This email is already registered.";
                }
            }
            catch (Exception)
            {
                MessageText.Text =
                    "Unable to create account. Check database connection.";
            }
        }

        private void OpenSignIn_Click(
            object sender,
            System.Windows.Input.MouseButtonEventArgs e)
        {
            SignInWindow login = new SignInWindow();

            login.Show();

            this.Close();
        }
    }
}
