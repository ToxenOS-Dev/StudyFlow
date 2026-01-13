using StudyFlow.Models;
using StudyFlow.ViewModels;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace StudyFlow.Views
{
    public partial class ProgressWindow : Window
    {
        private MainViewModel _vm;
        private List<StudyTask> _filteredTasks = new();

        public ProgressWindow(MainViewModel vm)
        {
            InitializeComponent();
            _vm = vm;

            _filteredTasks = _vm.Tasks.ToList();
            TaskList.ItemsSource = _filteredTasks;

            _vm.Tasks.CollectionChanged += (s, e) =>
            {
                ApplyFilter();
            };

            UpdateStats();
        }

        private void SearchBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            string search = SearchBox.Text?.ToLower() ?? "";

            _filteredTasks = _vm.Tasks
                .Where(t =>
                    (t.Title?.ToLower().Contains(search) ?? false) ||
                    (t.Subject?.ToLower().Contains(search) ?? false))
                .ToList();

            TaskList.ItemsSource = _filteredTasks;
            UpdateStats();
        }

        private void UpdateStats()
        {
            int total = _filteredTasks.Count;
            int completed = _filteredTasks.Count(t => t.IsCompleted);

            int percent = total == 0 ? 0 : (int)((double)completed / total * 100);

            CompletionText.Text = total == 0
                ? "No matching projects"
                : $"{completed} / {total} completed ({percent}%)";

            CompletionBar.Value = percent;
        }
    }
}
