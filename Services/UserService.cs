using System.Collections.Generic;
using System.Threading.Tasks;
using UsersApi.Models;
using UsersApi.Repositories;

namespace UsersApi.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;
        public UserService(IUserRepository repo)
        {
            _repo = repo;
        }

        public Task<IEnumerable<User>> GetAllAsync() => _repo.GetAllAsync();

        public Task<User?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);

        public Task<User> AddAsync(User user) => _repo.AddAsync(user);

        public Task<User?> UpdateAsync(User user) => _repo.UpdateAsync(user);

        public Task<bool> DeleteAsync(int id) => _repo.DeleteAsync(id);
    }
}
