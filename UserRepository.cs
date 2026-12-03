using Microsoft.EntityFrameworkCore;
using ConsoleApp7.Entities;

namespace ConsoleApp7.Repositories
{
    public class UserRepository : GenericRepository<User>
    {
        public UserRepository(OurContext context) : base(context){}

        // CREATE
        public bool CreateUser(User user)
        {
            bool u = context.Users.Any(
                u => u.UserName == user.UserName);

            if (u)
                return false;

            return Add(user);
        }
        // READدالة خاصة بالمستخدمين
        public List<User> GetUsersBornAfter2000()
        {
            return context.Users.AsNoTracking()
                .Where(u => u.BirthDate.Year > 2000)
                .ToList();
        }
        // UPDATEللمستخدم العادي
        public bool UpdateMyAccount(User user)
        {
            User? u = GetById(user.UserId);

            if (u == null)
                return false;

            u.UserName = user.UserName;
            u.BirthDate = user.BirthDate;

            return context.SaveChanges() > 0;
        }

        // UPDATE للـ Admin
        public bool UpdateAnyUser(User user)
        {
            User? u = GetById(user.UserId);

            if (u == null)
                return false;

            u.UserName = user.UserName;
            u.BirthDate = user.BirthDate;
            u.UserRole = user.UserRole;
            u.IsBanned = user.IsBanned;

            return context.SaveChanges() > 0;
        }

        // DELETE
        public bool DeleteUser(int id)
        {
            User? user = GetById(id);

            if (user == null)
                return false;

            return Delete(user);
        }
    }
}

