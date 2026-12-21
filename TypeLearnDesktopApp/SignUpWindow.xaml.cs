
using System;
using System.Net.Mail;
using System.Threading.Tasks;
using System.Windows;
using TypeLearnDesktopApp.Services;

namespace TypeLearnDesktopApp
{
    public partial class SignUpWindow : Window
    {
        private readonly AuthService authService = new AuthService();

        public SignUpWindow()
        {
            InitializeComponent();
        }

        private async void SignUp_Click(
            object sender, RoutedEventArgs e)
        {
            // Clear previous error messages.
            MessageText.Text = "";

            string name = NameBox.Text.Trim();
            string email = EmailBox.Text.Trim();
            string password = PasswordBox.Password;
            string confirm = ConfirmPasswordBox.Password;

            // 1. Empty field validation.
            if (string.IsNullOrWhiteSpace(name))
            {
                ShowError("Please enter your full name.");
                NameBox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                ShowError("Please enter your email address.");
                EmailBox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                ShowError("Please enter a password.");
                PasswordBox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(confirm))
            {
                ShowError("Please confirm your password.");
                ConfirmPasswordBox.Focus();
                return;
            }

            // 2. Name validation.
            if (name.Length < 3)
            {
                ShowError("Full name must contain at least 3 characters.");
                NameBox.Focus();
                return;
            }

            // 3. Email validation.
            if (!IsValidEmail(email))
            {
                ShowError("Please enter a valid email address, e.g. user@example.com.");
                EmailBox.Focus();
                return;
            }

            // 4. Password length validation.
            if (password.Length < 8)
            {
                ShowError("Password must contain at least 8 characters.");
                PasswordBox.Focus();
                return;
            }

            // 5. Password complexity validation.
            if (!password.Any(char.IsLetter))
            {
                ShowError("Password must contain at least one letter.");
                PasswordBox.Focus();
                return;
            }

            if (!password.Any(char.IsDigit))
            {
                ShowError("Password must contain at least one number.");
                PasswordBox.Focus();
                return;
            }

            // 6. Password confirmation.
            if (password != confirm)
            {
                ShowError("Passwords do not match. Please try again.");
                ConfirmPasswordBox.Clear();
                ConfirmPasswordBox.Focus();
                return;
            }

            try
            {
                // Prevent multiple registration requests.
                IsEnabled = false;
                MessageText.Text = "Creating your account...";

                bool registered = await authService.RegisterUser(
                    name, email, password);

                if (registered)
                {
                    MessageBox.Show(
                        "Your account has been created successfully. You can now sign in.",
                        "Registration Successful",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    SignInWindow login = new SignInWindow();
                    login.Show();

                    Close();
                }
                else
                {
                    ShowError(
                        "An account with this email address already exists. Please use another email or sign in.");
                }
            }
            catch (Exception ex)
            {
                // Keep technical details in the debug output.
                System.Diagnostics.Debug.WriteLine(
                    "Registration Error: " + ex);

                ShowError(GetRegistrationError(ex));
            }
            finally
            {
                IsEnabled = true;
            }
        }

        private void ShowError(string message)
        {
            MessageText.Text = message;
            MessageText.Foreground =
                new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(211, 65, 65));
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var address = new MailAddress(email);

                return address.Address == email &&
                       email.Contains('.') &&
                       !email.EndsWith(".");
            }
            catch
            {
                return false;
            }
        }

        private string GetRegistrationError(Exception ex)
        {
            Exception actualException = ex;

            while (actualException.InnerException != null)
            {
                actualException = actualException.InnerException;
            }

            string error = actualException.Message.ToLowerInvariant();

            if (error.Contains("duplicate") ||
                error.Contains("unique constraint") ||
                error.Contains("23505"))
            {
                return "This email address is already registered. Please use another email.";
            }

            if (error.Contains("timeout") ||
                error.Contains("timed out"))
            {
                return "The database request timed out. Please try again.";
            }

            if (error.Contains("connection refused") ||
                error.Contains("could not connect") ||
                error.Contains("connection is not open"))
            {
                return "Cannot connect to the database. Please check your database service and try again.";
            }

            if (error.Contains("password authentication failed"))
            {
                return "Database authentication failed. Please contact the application administrator.";
            }

            if (error.Contains("does not exist") ||
                error.Contains("undefined table"))
            {
                return "The required database table could not be found. Please contact the application administrator.";
            }

            return "Registration failed due to an unexpected error. Please try again.";
        }

        private void OpenSignIn_Click(
            object sender,
            System.Windows.Input.MouseButtonEventArgs e)
        {
            SignInWindow login = new SignInWindow();
            login.Show();

            Close();
        }
    }
}
