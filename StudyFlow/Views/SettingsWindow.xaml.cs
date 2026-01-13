using System.Windows;

namespace StudyFlow.Views
{
    public partial class SettingsWindow : Window
    {
        public SettingsWindow()
        {
            InitializeComponent();
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "Logging out will delete all projects from this session.\n\nAre you sure?",
                "Logout Warning",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                var login = new LoginWindow();

                // Set login as the new app main window
                Application.Current.MainWindow = login;

                login.Show();

                // Hide the current main window instead of closing the app
                if (Owner != null)
                    Owner.Hide();
            }
        }

    }
}
