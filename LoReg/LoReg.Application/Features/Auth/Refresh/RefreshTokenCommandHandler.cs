using LoReg.Application.DTO_s;
using LoReg.Application.Features.Auth.Common;
using LoReg.Application.Interfaces;
using LoReg.Domain.Exceptions;
using LoReg.Domain.Repositories.Interfaces;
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
        private readonly IIdentityService _identityService;
        private readonly ITokenGenerationHelper _tokenGenerationHelper;

        public RefreshTokenCommandHandler(
            IRefreshTokenRepository refreshTokenRepository,
            IIdentityService identityService,
            ITokenGenerationHelper tokenGenerationHelper)
        {
            _refreshTokenRepository = refreshTokenRepository;
            _identityService = identityService;
            _tokenGenerationHelper = tokenGenerationHelper;
        }
        public async Task<AuthResponseDto> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
        {
            var existingToken = await _refreshTokenRepository.GetByTokenAsync(request.RefreshToken);

            if (existingToken is null)
                throw new InvalidRefreshTokenException();

            if (existingToken.IsRevoked)
            {
                var activeTokens = await _refreshTokenRepository.GetActiveTokenByUserIdAsync(existingToken.UserId);
                foreach (var token in activeTokens)
                {
                    token.IsRevoked = true;
                    await _refreshTokenRepository.UpdateAsync(token);
                }

                throw new RefreshTokenReuseException();
            }

            if (existingToken.IsExpired)
                throw new InvalidRefreshTokenException();

            var user = await _identityService.FindByIdAsync(existingToken.UserId);
            if (user is null)
                throw new InvalidRefreshTokenException();

          
            existingToken.IsRevoked = true;
            await _refreshTokenRepository.UpdateAsync(existingToken);

         
            return await _tokenGenerationHelper.GenerateAuthResponseAsync(user);
        }
    }
}

