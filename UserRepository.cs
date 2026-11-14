
using Microsoft.EntityFrameworkCore;
using ConsoleApp7.Entities;



namespace ConsoleApp7.Repositories
{
    public class UserRepository
    {
        private OurContext context = new OurContext();

        // CREATE
        public bool CreateUser(User user)
        {
            context.Users.Add(user);
            return context.SaveChanges() > 0;//int=>bool
        }

        // READ
        public List<User> GetAllUsers()
        {
            return context.Users.ToList();
        }

        public User? GetUserById(int id)
        {
            return context.Users.Find(id);
        }
        public List<User> GetUsersBornAfter2000()
        {
            return context.Users
                .Where(u => u.BirthDate.Year > 2000)
                .ToList();
        }

        // UPDATE
        public bool UpdateMyAccount(User user)//للمستخدم العادي
        {
            User? existingUser = GetUserById(user.UserId);

            if (existingUser == null)
                return false;

            existingUser.UserName = user.UserName;//اسم المستخدم القديم يساوي الاسم الجديد
            existingUser.BirthDate = user.BirthDate;

            return context.SaveChanges() > 0;
        }
        public bool UpdateAnyUser(User user)//لل ADMIN فقط
        {
            User? existingUser = GetUserById(user.UserId);

            if (existingUser == null)
                return false;

            existingUser.UserName = user.UserName;
            existingUser.BirthDate = user.BirthDate;
            existingUser.UserRole = user.UserRole;
            existingUser.IsBanned = user.IsBanned;

            return context.SaveChanges() > 0;
        }

        public bool UpdateUser(User user)
        {
            context.Users.Update(user);
            return context.SaveChanges() > 0;
        }

        // DELETE
        public bool DeleteUser(int id)
        {
            User? user = context.Users.FirstOrDefault(u => u.UserId == id);

            if (user == null)
                return false;

            context.Users.Remove(user);
            return context.SaveChanges() > 0;
        }
        
    }
}
