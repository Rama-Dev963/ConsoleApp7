using ConsoleApp7.Entities;

namespace ConsoleApp7.Repositories
{
    public class CategoryRepository : GenericRepository<Category>
    {
        public CategoryRepository(OurContext context) : base(context){ }
        
    }
}
