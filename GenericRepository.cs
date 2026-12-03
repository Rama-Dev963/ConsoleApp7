using Microsoft.EntityFrameworkCore;
using ConsoleApp7.Entities;
namespace ConsoleApp7.Repositories
{
    public class GenericRepository<T> where T : class
    {
        protected OurContext context = new OurContext();


        /* public GenericRepository(OurContext context)
         {
             this.context = context; Dependency Injection ==> over engineering !!
         }*/

        public List<T> GetAll()
        {
            return context.Set<T>().AsNoTracking().ToList();//Set<T>(): اختار جدول النوع T
        }

        public T? GetById(int id)
        {
            return context.Set<T>().Find(id);
        }

        public bool Add(T entity)
        {
            context.Set<T>().Add(entity);
            return context.SaveChanges() > 0;
        }

        public bool Update(T entity)
        {
            context.Set<T>().Update(entity);
            return context.SaveChanges() > 0;
        }

        public bool Delete(T entity)
        {
            context.Set<T>().Remove(entity);
            return context.SaveChanges() > 0;
        }
    }
}
