using HW16.Entities;
using HW16.Infrastructure.DataAccess.Repositories;

namespace HW16.Services
{
    public class UserService
    {
        private readonly UserRepository _repo = new();

        public User? Login(string username, string password)
        {
            var user = _repo.GetByUsername(username);
            if (user == null || user.Password != password)
                return null;
            return user;
        }

        public List<User> GetAllUsers()
        {
            return _repo.GetAll();
        }
    }
}
