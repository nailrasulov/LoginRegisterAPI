using LoReg.Domain.Entities;
using LoReg.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens.Experimental;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoReg.Infrastructure.Persistence.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsByEmailAsync(string email)
        {
            var exists = await _context.Users.AnyAsync(x => x.Email == email); 
            return exists;
        }

        public async Task<bool> ExistsByUsernameAsync(string username)
        {
            var exists = await _context.Users.AnyAsync(x => x.UserName == username);
            return exists;
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            var user = await _context.Users
                                    .Include(x => x.Gender)
                                    .FirstOrDefaultAsync(x => x.Email == email);
            return user;
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            var user = await _context.Users
                                    .Include(x => x.Gender)
                                    .FirstOrDefaultAsync(x => x.Id == id);
            return user;
        }

        public async Task<User?> GetByUsernameAsync(string username)
        {
            var user = await _context.Users
                                    .Include(x => x.Gender)
                                    .FirstOrDefaultAsync(x => x.UserName == username);
            return user;
        }

        public async Task UpdateAsync(User user)
        {
             _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }
    }
}
