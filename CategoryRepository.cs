using ConsoleApp7.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp7.Repositories
{
    public class CategoryRepository
    {
        private OurContext context = new OurContext();

        // CREATE
        public bool CreateCategory(Category category)
        {
            context.Categories.Add(category);
            return context.SaveChanges() > 0;
        }

        // READ
        public List<Category> GetAllCategories()
        {
            return context.Categories.ToList();
        }
        public Category? GetCategoryById(int id)
        {
            return context.Categories
                .FirstOrDefault(c => c.CategoryId == id);
        }

        // UPDATE
        public bool UpdateCategory(Category category)
        {
            context.Categories.Update(category);
            return context.SaveChanges() > 0;
        }

        // DELETE
        public bool DeleteCategory(int id)
        {
            Category? category = GetCategoryById(id);

            if (category == null)
                return false;

            context.Categories.Remove(category);
            return context.SaveChanges() > 0;
        }
    }
}
