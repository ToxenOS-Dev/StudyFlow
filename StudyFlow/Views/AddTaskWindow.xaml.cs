using System;
using System.Windows;

namespace StudyFlow.Views
{
    public partial class AddTaskWindow : Window
    {
        public string TaskTitle { get; private set; } = "";
        public string TaskSubject { get; private set; } = "";
        public DateTime TaskDueDate { get; private set; } = DateTime.Today;

        public AddTaskWindow()
        {
            InitializeComponent();
            DueDatePicker.SelectedDate = DateTime.Today;
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleBox.Text))
            {
                MessageBox.Show("Please enter a title.");
                return;
            }

            TaskTitle = TitleBox.Text;
            TaskSubject = string.IsNullOrWhiteSpace(SubjectBox.Text) ? "General" : SubjectBox.Text;
            TaskDueDate = DueDatePicker.SelectedDate ?? DateTime.Today;

            DialogResult = true;
        }
    }
}
