using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LoReg.Application.DTO_s;
using LoReg.Application.Interfaces;
using LoReg.Domain.Entities;
using LoReg.Domain.Exceptions;
using LoReg.Domain.Repositories.Interfaces;

namespace LoReg.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ITokenService _tokenService;
        public AuthService(IUserRepository userRepository, IRefreshTokenRepository refreshTokenRepository, IPasswordHasher passwordHasher, ITokenService tokenService)
        {
            _userRepository = userRepository;
            _refreshTokenRepository = refreshTokenRepository;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
        }

        public async Task<AuthResponseDto> LoginAsync(LoginUserDto dto)
        {
            var user = await _userRepository.GetUserByEmailAsync(dto.Email);

            if(user == null)
            {
                throw new InvalidCredentialsException();
            }

            var isPasswordValid = _passwordHasher.Verify(dto.Password, user.PasswordHash);
            if(!isPasswordValid)
            {
                throw new InvalidCredentialsException();
            }

            return await GenerateAuthResponseAsync(user);
        }

        public async Task<UserResponseDto> RegisterAsync(RegisterUserDto dto)
        {
            var existingUser = await _userRepository.ExistsByEmailAsync(dto.Email);
            if(existingUser)
            {
                throw new UserAlreadyExistsException(dto.Email);
            }

            var user = new User
            {
                Username = dto.UserName,
                Email = dto.Email,
                PasswordHash = _passwordHasher.HashPassword(dto.Password),
                CreatedAt = DateTime.UtcNow
            };

            await _userRepository.AddAsync(user);   

            return MapToUserResponse(user);
        }

        public async Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenRequestDto dto)
        {
            var existingToken = await _refreshTokenRepository.GetByTokenAsync(dto.RefreshToken);
            if (existingToken == null)
            {
                throw new InvalidRefreshTokenException();
            }

            if(existingToken.IsRevoked)
            {
                var activeTokens = await _refreshTokenRepository.GetActiveTokenByUserIdAsync(existingToken.UserId);
                foreach(var token in activeTokens)
                {
                    token.IsRevoked = true; 
                    await _refreshTokenRepository.UpdateAsync(token);   
                }

                throw new RefreshTokenReuseException();
            }

            if(existingToken.IsExpired)
            {
                throw new InvalidRefreshTokenException();
            }

            var user = await _userRepository.GetUserByIdAsync(existingToken.UserId);
            if(user == null)
            {
                throw new InvalidRefreshTokenException();
            }

            existingToken.IsRevoked = true;
            await _refreshTokenRepository.UpdateAsync(existingToken);

            return await GenerateAuthResponseAsync(user);
        }

        private async Task<AuthResponseDto> GenerateAuthResponseAsync(User user)
        {
            var accessToken = _tokenService.GenerateAccessToken(user);
            var refreshTokenValue = _tokenService.GenerateRefreshToken();

            var refreshToken = new RefreshToken
            {
                Token = refreshTokenValue,
                UserId = user.Id,
                User = user,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                IsRevoked = false
            };

            await _refreshTokenRepository.AddAsync(refreshToken);

            var result = new AuthResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshTokenValue,
                User = MapToUserResponse(user)
            };

            return result;
        }

        private static UserResponseDto MapToUserResponse(User user) => new()
        {
            Id = user.Id,
            Email = user.Email,
            Username = user.Username,
            CreatedAt = user.CreatedAt
        };

        public async Task LogoutAsync(LogoutRequestDto dto)
        {
            var existingToken = await _refreshTokenRepository.GetByTokenAsync(dto.RefreshToken);
            if (existingToken == null || !existingToken.IsActive)
            {
                return;
            }

            existingToken.IsRevoked = true;
            await _refreshTokenRepository.UpdateAsync(existingToken);
        }

        public async Task<UserResponseDto> GetMeAsync(int userId)
        {
            var user = await _userRepository.GetUserByIdAsync(userId);
            if(user==null)
            {
                throw new InvalidCredentialsException();
            }

            return MapToUserResponse(user);
        }
    }
}
