
using System;
using System.Windows;
using System.Windows.Controls;
using TypeLearnDesktopApp.Models;
using TypeLearnDesktopApp.Services;

namespace TypeLearnDesktopApp.Views
{
    public partial class SettingsView : UserControl
    {
        private readonly User _user;
        private readonly AuthService _authService = new();

        public event Action<int>? TimeoutChanged;

        public SettingsView(User user)
        {
            InitializeComponent();

            _user = user;

            int timeout = user.SessionTimeoutMinutes;

            for (int i = 0; i < TimeoutComboBox.Items.Count; i++)
            {
                if (TimeoutComboBox.Items[i] is ComboBoxItem item &&
                    int.TryParse(item.Tag?.ToString(), out int minutes) &&
                    minutes == timeout)
                {
                    TimeoutComboBox.SelectedIndex = i;
                    break;
                }
            }
        }

        private async void ChangePassword_Click(
            object sender, RoutedEventArgs e)
        {
            string currentPassword = CurrentPasswordBox.Password;
            string newPassword = NewPasswordBox.Password;
            string confirmPassword = ConfirmPasswordBox.Password;

            PasswordMessage.Foreground =
                System.Windows.Media.Brushes.Red;

            if (string.IsNullOrWhiteSpace(currentPassword) ||
                string.IsNullOrWhiteSpace(newPassword) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                PasswordMessage.Text =
                    "Please complete all password fields.";
                return;
            }

            if (newPassword.Length < 8)
            {
                PasswordMessage.Text =
                    "New password must contain at least 8 characters.";
                return;
            }

            if (newPassword != confirmPassword)
            {
                PasswordMessage.Text =
                    "New passwords do not match.";
                return;
            }

            if (currentPassword == newPassword)
            {
                PasswordMessage.Text =
                    "New password must be different from the current password.";
                return;
            }

            try
            {
                bool changed = await _authService.ChangePasswordAsync(
                    _user.UserId,
                    currentPassword,
                    newPassword);

                if (!changed)
                {
                    PasswordMessage.Text =
                        "Current password is incorrect.";
                    return;
                }

                PasswordMessage.Foreground =
                    System.Windows.Media.Brushes.Green;

                PasswordMessage.Text =
                    "Password changed successfully.";

                CurrentPasswordBox.Clear();
                NewPasswordBox.Clear();
                ConfirmPasswordBox.Clear();
            }
            catch (Exception ex)
            {
                PasswordMessage.Text =
                    "Unable to change password: " + ex.Message;
            }
        }

        private async void SaveTimeout_Click(
            object sender, RoutedEventArgs e)
        {
            if (TimeoutComboBox.SelectedItem is not ComboBoxItem item ||
                !int.TryParse(item.Tag?.ToString(), out int minutes))
            {
                TimeoutMessage.Text =
                    "Please select a valid timeout.";
                return;
            }

            try
            {
                bool saved =
                    await _authService.UpdateSessionTimeoutAsync(
                        _user.UserId, minutes);

                if (!saved)
                {
                    TimeoutMessage.Text =
                        "Unable to save session settings.";
                    return;
                }

                _user.SessionTimeoutMinutes = minutes;

                TimeoutChanged?.Invoke(minutes);

                TimeoutMessage.Foreground =
                    System.Windows.Media.Brushes.Green;

                TimeoutMessage.Text =
                    $"Automatic logout set to {minutes} minutes.";
            }
            catch (Exception ex)
            {
                TimeoutMessage.Text =
                    "Unable to save settings: " + ex.Message;
            }
        }
    }
}
