using System.Windows;
using System.Windows.Controls;

namespace RestroTrack
{
    public partial class LoginWindow : Window
    {
        private bool showPassword = false;

        public LoginWindow()
        {
            InitializeComponent();
        }

        private void TogglePassword_Click(object sender, RoutedEventArgs e)
        {
            showPassword = !showPassword;
            if (showPassword)
            {
                ShowPasswordTextBox.Text = PasswordBox.Password;
                ShowPasswordTextBox.Visibility = Visibility.Visible;
                PasswordBox.Visibility = Visibility.Collapsed;
                ToggleButton.Content = "Hide";
            }
            else
            {
                PasswordBox.Password = ShowPasswordTextBox.Text;
                PasswordBox.Visibility = Visibility.Visible;
                ShowPasswordTextBox.Visibility = Visibility.Collapsed;
                ToggleButton.Content = "Show";
            }
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameTextBox.Text;
            string password = showPassword ? ShowPasswordTextBox.Text : PasswordBox.Password;

            if (username == "admin" && password == "1234") { 

                Dashboard dashboard = new Dashboard();
                dashboard.Show();
                this.Close();

             }

            else
                MessageBox.Show("Invalid Username or Password", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
