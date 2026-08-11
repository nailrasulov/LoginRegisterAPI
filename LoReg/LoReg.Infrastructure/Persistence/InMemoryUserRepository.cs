using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LoReg.Domain.Entities;
using LoReg.Domain.Repositories.Interfaces;

namespace LoReg.Infrastructure.Persistence
{
    public class InMemoryUserRepository : IUserRepository
    {
        private readonly ConcurrentDictionary<int, User> _users = new();
        private int _nextId = 1;
        public Task AddAsync(User user)
        {
            user.Id = Interlocked.Increment(ref _nextId) - 1;
            _users[user.Id] = user;
            return Task.CompletedTask;
        }

        public Task<bool> ExistsByEmailAsync(string email)
        {
            var exists = _users.Values.Any(u=>
                u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
            return Task.FromResult(exists); 
        }

        public Task<User?> GetUserByEmailAsync(string email)
        {
            var user = _users.Values.FirstOrDefault(u =>
                u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
            return Task.FromResult(user);
        }

        public Task<User?> GetUserByIdAsync(int id)
        {
            _users.TryGetValue(id, out var user);
            return Task.FromResult(user);
        }
    }
}
