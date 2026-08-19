using LoReg.Application.DTO_s;
using LoReg.Application.Features.Auth.Common;
using LoReg.Application.Interfaces;
using LoReg.Domain.Exceptions;
using LoReg.Domain.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoReg.Application.Features.Auth.Refresh
{
    public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, AuthResponseDto>
    {
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly IUserRepository _userRepository;
        private readonly ITokenGenerationHelper _tokenGenerationHelper;

        public RefreshTokenCommandHandler(
            IRefreshTokenRepository refreshTokenRepository,
            IUserRepository userRepository,
            ITokenGenerationHelper tokenGenerationHelper)
        {
            _refreshTokenRepository = refreshTokenRepository;
            _userRepository = userRepository;
            _tokenGenerationHelper = tokenGenerationHelper;
        }
        public async Task<AuthResponseDto> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
        {
            var existingToken = await _refreshTokenRepository.GetByTokenAsync(request.RefreshToken);

            if (existingToken is null)
            {
                throw new ResultException(ErrorCode.InvalidRefreshToken, "Refresh token etibarsızdır və ya vaxtı bitib.");
            }

            if (existingToken.IsRevoked)
            {
                var activeTokens = await _refreshTokenRepository.GetActiveTokenByUserIdAsync(existingToken.UserId);
                foreach (var token in activeTokens)
                {
                    token.IsRevoked = true;
                    await _refreshTokenRepository.UpdateAsync(token);
                }

                throw new ResultException(ErrorCode.RefreshTokenReuse, "Refresh token artıq istifadə olunub. Bütün sessiyalar ləğv edildi.");
            }

            if (existingToken.IsExpired)
                throw new ResultException(ErrorCode.InvalidRefreshToken ,"Refresh token etibarsızdır və ya vaxtı bitib.");

            var user = await _userRepository.GetByIdAsync(existingToken.UserId);
            if (user is null)
                throw new ResultException(ErrorCode.InvalidRefreshToken, "Refresh token etibarsızdır və ya vaxtı bitib.");

            existingToken.IsRevoked = true;
            await _refreshTokenRepository.UpdateAsync(existingToken);

            return await _tokenGenerationHelper.GenerateAuthResponseAsync(user);
        }
    }
}

