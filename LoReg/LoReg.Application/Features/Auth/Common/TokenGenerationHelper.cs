using LoReg.Application.DTO_s;
using LoReg.Application.Interfaces;
using LoReg.Domain.Entities;
using LoReg.Domain.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoReg.Application.Features.Auth.Common
{
    public class TokenGenerationHelper : ITokenGenerationHelper
    {
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly ITokenService _tokenService;

        public TokenGenerationHelper(IRefreshTokenRepository refreshTokenRepository, ITokenService tokenService)
        {
            _refreshTokenRepository = refreshTokenRepository;
            _tokenService = tokenService;
        }

        public async Task<AuthResponseDto> GenerateAuthResponseAsync(UserResponseDto user)
        {
            var accessToken = _tokenService.GenerateAccessToken(user.Id, user.Username, user.FullName, user.Role);
            var refreshTokenValue = _tokenService.GenerateRefreshToken();

            var refreshToken = new RefreshToken
            {
                Token = refreshTokenValue,
                UserId = user.Id,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                IsRevoked = false
            };

            await _refreshTokenRepository.AddAsync(refreshToken);

            return new AuthResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshTokenValue,
                User = user
            };
        }
    }
}
