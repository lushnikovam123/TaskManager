using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using TaskManager.Models;

namespace TaskManager.Services
{
    public class JsonService
    {
        public void Export(string path, List<TaskItem> tasks)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(path, JsonSerializer.Serialize(tasks, options));
        }

        public List<TaskItem> Import(string path)
        {
            var json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<List<TaskItem>>(json) ?? new List<TaskItem>();
        }
    }
}