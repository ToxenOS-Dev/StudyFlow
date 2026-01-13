using StudyFlow.Models;
using System;
using System.Collections.ObjectModel;

namespace StudyFlow.ViewModels
{
    public class MainViewModel
    {
        public User CurrentUser { get; set; }
        public ObservableCollection<StudyTask> Tasks { get; set; }

        public MainViewModel(User user)
        {
            CurrentUser = user;
            Tasks = new ObservableCollection<StudyTask>();
        }

        public void AddTask(string title, string subject, DateTime dueDate)
        {
            Tasks.Add(new StudyTask
            {
                Title = title,
                Subject = subject,
                DueDate = dueDate,
                IsCompleted = false
            });
        }

        public void RemoveTask(StudyTask task)
        {
            if (task != null && Tasks.Contains(task))
                Tasks.Remove(task);
        }
    }
}
