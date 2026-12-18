using System;

namespace TaskManager.Models
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public string Category { get; set; } = "Личное";
        public string Priority { get; set; } = "Средний";
        public bool IsDone { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}