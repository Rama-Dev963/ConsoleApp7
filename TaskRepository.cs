using ConsoleApp7.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Task = ConsoleApp7.Entities.Task;


namespace ConsoleApp7.Repostories
{
    public class TaskRepository
    {
        private OurContext context = new OurContext();

        //CREATE
        public bool CreateTask(Task task)
        {
            context.Tasks.Add(task);
            return context.SaveChanges() > 0;
        }
        //READ

        public List<Task> GetTasksByUserId(int userId)
        {
            return context.Tasks
                .Where(t => t.UserId == userId)
                .ToList();
        }
        public List<Task> GetUncompletedTasks()
        {
            return context.Tasks
                .Where(t => t.IsCompleted == false)
                .ToList();
        }
        public List<Task> GetAllTasks()
        {
            return context.Tasks.ToList();
        }
        public Task? GetTaskById(int id)
        {
            return context.Tasks.FirstOrDefault(t => t.TaskId == id);
        }
        public List<Task> GetCompletedTasks()
        {
            return context.Tasks
                .Where(t => t.IsCompleted == true)
                .ToList();
        }
        public List<Task> GetOverdueTasks()
        {
            return context.Tasks
                .Where(t => t.DueDate < DateTime.Now && t.IsCompleted == false)
                .ToList();
        }
        //UPDATE

        public bool UpdateAnyTask(Task task)//لا تتحقق من صاحب المهمة، وتسمح بتعديلها لأي مسؤول يستدعيها
        {
            Task? existingTask = GetTaskById(task.TaskId);

            if (existingTask == null)
                return false;

            existingTask.Title = task.Title;
            existingTask.ScheduledAt = task.ScheduledAt;
            existingTask.DueDate = task.DueDate;
            existingTask.IsCompleted = task.IsCompleted;
            existingTask.UserId = task.UserId;
            existingTask.CategoryId = task.CategoryId;
            existingTask.PriorityId = task.PriorityId;

            return context.SaveChanges() > 0;
        }
        public bool UpdateMyTask(Task task, int currentUserId)//تتحقق أن المهمة تخص المستخدم الحالي
        {
            Task? existingTask = GetTaskById(task.TaskId);

            if (existingTask == null)
                return false;

            if (existingTask.UserId != currentUserId)
                return false;

            existingTask.Title = task.Title;
            existingTask.ScheduledAt = task.ScheduledAt;
            existingTask.DueDate = task.DueDate;
            existingTask.IsCompleted = task.IsCompleted;
            existingTask.CategoryId = task.CategoryId;
            existingTask.PriorityId = task.PriorityId;

            return context.SaveChanges() > 0;
        }
        public bool UpdateTask(Task task)
        {
            context.Tasks.Update(task);
            return context.SaveChanges() > 0;
        }
        //DELETE
        public bool DeleteTask(int id)
        {
            Task? task = GetTaskById(id);

            if (task == null)
                return false;

            context.Tasks.Remove(task);
            return context.SaveChanges() > 0;
        }

    }
}
