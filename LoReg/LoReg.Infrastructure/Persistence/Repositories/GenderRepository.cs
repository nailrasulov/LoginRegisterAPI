using LoReg.Domain.Entities;
using LoReg.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoReg.Infrastructure.Persistence.Repositories
{
    public class GenderRepository : IGenderRepository
    {
        private readonly AppDbContext _context;
        public GenderRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Gender?> GetByIdAsync(int id)
        {
            var gender = await _context.Genders.FirstOrDefaultAsync(x => x.Id == id);
            return gender;
        }
    }
}
