using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LoReg.Domain.Entities;

namespace LoReg.Domain.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetUserByIdAsync(int id);

        Task<User?> GetUserByEmailAsync(string email);

        Task<bool> ExistsByEmailAsync(string email);

        Task AddAsync(User user);   
    }
}
