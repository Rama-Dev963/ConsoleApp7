using ConsoleApp7.Entities;
using Microsoft.EntityFrameworkCore;
using Task = ConsoleApp7.Entities.Task;

namespace ConsoleApp7.Repositories
{
    public class TaskRepository : GenericRepository<Task>
    {
        public TaskRepository(OurContext context) : base(context) { }
        // READ 
        public List<Task> GetTasksByUserId(int userId)
        {
            return context.Tasks.AsNoTracking()
                .Where(t => t.UserId == userId)
                .ToList();
        }

        public List<Task> GetUncompletedTasks()
        {
            return context.Tasks.AsNoTracking()
                .Where(t => t.IsCompleted == false)
                .ToList();
        }

        public List<Task> GetCompletedTasks()
        {
            return context.Tasks.AsNoTracking()
                .Where(t => t.IsCompleted == true)
                .ToList();
        }

        public List<Task> GetOverdueTasks()
        {
            return context.Tasks.AsNoTracking()
                .Where(t => t.DueDate < DateTime.Now && t.IsCompleted == false)
                .ToList();
        }
        // UPDATE
        public bool UpdateAnyTask(Task task)
        {
            Task? t = GetById(task.TaskId);

            if (t == null)
                return false;

            t.Title = task.Title;
            t.ScheduledAt = task.ScheduledAt;
            t.DueDate = task.DueDate;
            t.IsCompleted = task.IsCompleted;
            t.UserId = task.UserId;
            t.CategoryId = task.CategoryId;
            t.PriorityId = task.PriorityId;

            return context.SaveChanges() > 0;
        }

        public bool UpdateMyTask(Task task, int id)
        {
            Task? t = GetById(task.TaskId);

            if (t == null)
                return false;

            if (t.UserId != id)
                return false;

            t.Title = task.Title;
            t.ScheduledAt = task.ScheduledAt;
            t.DueDate = task.DueDate;
            t.IsCompleted = task.IsCompleted;
            t.CategoryId = task.CategoryId;
            t.PriorityId = task.PriorityId;

            return context.SaveChanges() > 0;
        }
    }
}
