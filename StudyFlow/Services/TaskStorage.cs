using StudyFlow.Models;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace StudyFlow.Services
{
    public static class TaskStorage
    {
        private static string Folder =>
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "UserData");

        private static string GetPath(string userId)
        {
            return Path.Combine(Folder, $"tasks_{userId}.json");
        }

        public static void Save(string userId, IEnumerable<StudyTask> tasks)
        {
            if (!Directory.Exists(Folder))
                Directory.CreateDirectory(Folder);

            string json = JsonSerializer.Serialize(tasks, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(GetPath(userId), json);
        }

        public static List<StudyTask> Load(string userId)
        {
            string path = GetPath(userId);

            if (!File.Exists(path))
                return new List<StudyTask>();

            string json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<List<StudyTask>>(json) ?? new List<StudyTask>();
        }
    }
}
