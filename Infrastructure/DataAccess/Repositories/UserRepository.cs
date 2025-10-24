using HW16.Entities;
using HW16.Infrastructure.DataBase;

namespace HW16.Infrastructure.DataAccess.Repositories
{
    public class UserRepository
    {

        private readonly AppDbContext _db = new();

        public User? GetByUsername(string username)
        {
            return _db.Users.FirstOrDefault(u => u.Username == username);
        }

    }
}
