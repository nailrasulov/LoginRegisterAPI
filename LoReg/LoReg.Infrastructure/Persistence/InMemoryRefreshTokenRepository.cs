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
    public class InMemoryRefreshTokenRepository : IRefreshTokenRepository
    {
        private readonly ConcurrentDictionary<int, RefreshToken> _tokens = new();
        private int _nextId = 1;

        public Task AddAsync(RefreshToken refreshToken)
        {
            refreshToken.Id = Interlocked.Increment(ref _nextId) - 1;
            _tokens[refreshToken.Id] = refreshToken;
            return Task.CompletedTask;
        }

        public Task<List<RefreshToken>> GetActiveTokenByUserIdAsync(int userId)
        {
            var result = _tokens.Values
                .Where(t=>t.UserId == userId && t.IsActive)
                .ToList();
            return Task.FromResult(result);
        }

        public Task<RefreshToken?> GetByTokenAsync(string token)
        {
            var result = _tokens.Values.FirstOrDefault(t=>t.Token == token);
            return Task.FromResult(result);     
        }

        public Task UpdateAsync(RefreshToken refreshToken)
        {
            _tokens[refreshToken.Id] = refreshToken;
            return Task.CompletedTask;
        }
    }
}
