using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp7.Entities
{
    public class Task
    {
        public int TaskId { get; set; }
        public int UserId { get; set; }
        public User User { get; set; } =null!;
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;
        public string Title { get; set; } = null!;
        public DateTime ScheduledAt { get; set; }
        public DateTime DueDate { get; set; }
        public bool IsCompleted { get; set; }
        public int PriorityId { get; set; }
        public Priority Priority { get; set; } = null!;
    }
}
