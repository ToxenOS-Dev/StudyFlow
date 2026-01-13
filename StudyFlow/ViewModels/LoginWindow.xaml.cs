using StudyFlow.Models;
using StudyFlow.ViewModels;
using System.Windows;

namespace StudyFlow.Views
{
    public partial class LoginWindow : Window
    {
        private LoginViewModel vm = new LoginViewModel();
        private bool passwordVisible = false;

        public LoginWindow()
        {
            InitializeComponent();
            DataContext = vm;
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            vm.Password = passwordVisible ? PasswordVisible.Text : PasswordHidden.Password;

            User? user = vm.Login();
            if (user == null)
            {
                MessageBox.Show("Enter username and password");
                return;
            }

            MainWindow main = new MainWindow(user);

            // THIS LINE IS CRITICAL
            Application.Current.MainWindow = main;

            main.Show();
            this.Hide();

        }

        private void Eye_Click(object sender, RoutedEventArgs e)
        {
            if (!passwordVisible)
            {
                PasswordVisible.Text = PasswordHidden.Password;
                PasswordVisible.Visibility = Visibility.Visible;
                PasswordHidden.Visibility = Visibility.Collapsed;
            }
            else
            {
                PasswordHidden.Password = PasswordVisible.Text;
                PasswordHidden.Visibility = Visibility.Visible;
                PasswordVisible.Visibility = Visibility.Collapsed;
            }

            passwordVisible = !passwordVisible;
        }

        private void PasswordHidden_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (!passwordVisible)
                vm.Password = PasswordHidden.Password;
        }
    }
}
