using StudyFlow.Models;
using StudyFlow.ViewModels;
using System.Windows;
using StudyFlow.Views;


namespace StudyFlow
{
    public partial class MainWindow : Window
    {
        public MainWindow(User user)
        {
            InitializeComponent();
            DataContext = new MainViewModel(user);
        }

        private void Progress_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is MainViewModel vm)
            {
                var win = new ProgressWindow(vm);
                win.Owner = this;
                win.Show();
            }

        }


        private void Settings_Click(object sender, RoutedEventArgs e)
        {
            var settings = new Views.SettingsWindow();
            settings.Owner = this;
            settings.ShowDialog();
        }

        private void AddProject_Click(object sender, RoutedEventArgs e)
        {
            var window = new Views.AddTaskWindow();
            window.Owner = this;

            if (window.ShowDialog() == true)
            {
                if (DataContext is ViewModels.MainViewModel vm)
                {
                    vm.AddTask(window.TaskTitle, window.TaskSubject, window.TaskDueDate);
                }
            }
        }

        private void DeleteSelectedTask()
        {
            if (DataContext is MainViewModel vm && TaskList.SelectedItem is StudyTask task)
            {
                vm.RemoveTask(task);
            }
        }

        protected override void OnKeyDown(System.Windows.Input.KeyEventArgs e)
        {
            base.OnKeyDown(e);

            if (e.Key == System.Windows.Input.Key.Delete)
            {
                DeleteSelectedTask();
            }
        }

        private void DeleteTask_Click(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement element &&
                element.DataContext is StudyTask task &&
                DataContext is MainViewModel vm)
            {
                vm.RemoveTask(task);
            }
        }


    }
}
