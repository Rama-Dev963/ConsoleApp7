using ConsoleApp7.Entities;

namespace ConsoleApp7.Repositories
{
    public class PriorityRepository : GenericRepository<Priority>
    {
        public PriorityRepository(OurContext context) : base(context) { }
        
    }
}
