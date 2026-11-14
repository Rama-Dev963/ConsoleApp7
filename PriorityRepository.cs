using ConsoleApp7.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp7.Repositories
{
    public class PriorityRepository
    {
        private OurContext context = new OurContext();

        // CREATE
        public bool CreatePriority(Priority priority)
        {
            context.Priorities.Add(priority);
            return context.SaveChanges() > 0;
        }

        // READ
        public List<Priority> GetAllPriorities()
        {
            return context.Priorities.ToList();
        }

        public Priority? GetPriorityById(int id)
        {
            return context.Priorities
                .FirstOrDefault(p => p.PriorityId == id);
        }

        // UPDATE
        public bool UpdatePriority(Priority priority)
        {
            context.Priorities.Update(priority);
            return context.SaveChanges() > 0;
        }

        // DELETE
        public bool DeletePriority(int id)
        {
            Priority? priority = GetPriorityById(id);

            if (priority == null)
                return false;

            context.Priorities.Remove(priority);
            return context.SaveChanges() > 0;
        }
    }
}
