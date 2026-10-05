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
    public class RefreshTokenRepository : IRefreshTokenRepository
    {
        private readonly AppDbContext _context;

        public RefreshTokenRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(RefreshToken refreshToken)
        {
            await _context.RefreshTokens.AddAsync(refreshToken);
            await _context.SaveChangesAsync();
        }

        public async Task<List<RefreshToken>> GetActiveTokenByUserIdAsync(int userId)
        {
            var tokens = await _context.RefreshTokens
                                    .Where(rt=>rt.UserId == userId 
                                            && !rt.IsRevoked
                                            && rt.ExpiresAt > DateTime.UtcNow
                                    ).ToListAsync();
            return tokens;

        }

        public async Task<RefreshToken?> GetByTokenAsync(string token)
        {
            var refreshToken = await _context.RefreshTokens
                                .FirstOrDefaultAsync(rt=>rt.Token==token);
            return refreshToken;
        }

        public Task UpdateAsync(RefreshToken refreshToken)
        {
            _context.RefreshTokens.Update(refreshToken);
            return _context.SaveChangesAsync();
        }
    }
}
