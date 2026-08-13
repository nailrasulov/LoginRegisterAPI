using LoReg.Application.DTO_s;
using LoReg.Application.Features.Auth.Common;
using LoReg.Application.Interfaces;
using LoReg.Domain.Exceptions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Authentication;
using System.Text;
using System.Threading.Tasks;

namespace LoReg.Application.Features.Auth.Login
{
    public class LoginUserCommandHandler : IRequestHandler<LoginUserCommand, AuthResponseDto>
    {
        private readonly IIdentityService _identityService;
        private readonly ITokenGenerationHelper _tokenGenerationHelper;

        public LoginUserCommandHandler(IIdentityService identityService, ITokenGenerationHelper tokenGenerationHelper)
        {
            _identityService = identityService;
            _tokenGenerationHelper = tokenGenerationHelper;
        }

        public async Task<AuthResponseDto> Handle(LoginUserCommand request, CancellationToken cancellationToken)
        {
            var checkResult = await _identityService.CheckPasswordAsync(request.Username, request.Password);

            switch (checkResult.Status)
            {
                case PasswordCheckStatus.Failed:
                    throw new InvalidCredentialException();
                case PasswordCheckStatus.LockedOut:
                    throw new AccountLockedOutException();
            }

            var user = await _identityService.FindByUsernameAsync(request.Username);    
            if(user == null)
            {
                throw new InvalidCredentialException();
            }   

            return await _tokenGenerationHelper.GenerateAuthResponseAsync(user);
        }
    }
}
