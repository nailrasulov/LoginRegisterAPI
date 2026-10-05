using LoReg.Application.DTO_s;
using LoReg.Application.Features.Auth.Common;
using LoReg.Application.Interfaces;
using LoReg.Domain.Exceptions;
using LoReg.Domain.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Security.Authentication;
using System.Text;
using System.Threading.Tasks;

namespace LoReg.Application.Features.Auth.Login
{
    public class LoginUserCommandHandler : IRequestHandler<LoginUserCommand, AuthResponseDto>
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ITokenGenerationHelper _tokenGenerationHelper;

        private const int MaxFailedAttempts = 5;
        private static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(15);

        public LoginUserCommandHandler(IUserRepository userRepository, IPasswordHasher passwordHasher, ITokenGenerationHelper tokenGenerationHelper)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;   
            _tokenGenerationHelper = tokenGenerationHelper;
        }

        public async Task<AuthResponseDto> Handle(LoginUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByUsernameAsync(request.Username);
            if(user==null || !user.IsActive)
            {
                throw new ResultException(ErrorCode.InvalidCredentials, "İstifadəçi adı və ya şifrə yanlışdır.");
            }

            if(user.IsLockedOut)
            {
                throw new ResultException(ErrorCode.AccountLockedOut, "Çoxsaylı yanlış cəhd! Hesabınız 15 dəqiqəlik bloklandı.");
            }

            var isValid = _passwordHasher.Verify(request.Password, user.PasswordHash);
            if(!isValid)
            {
                user.AccessFailedCount++;
                if(user.AccessFailedCount >= MaxFailedAttempts)
                {
                    user.LockoutEnd = DateTime.UtcNow.Add(LockoutDuration);
                    user.AccessFailedCount = 0;
                }
                await _userRepository.UpdateAsync(user);
                throw new ResultException(ErrorCode.InvalidCredentials, "İstifadəçi adı və ya şifrə yanlışdır.");
            }

            if(!user.EmailConfirmed)
            {
                throw new ResultException(ErrorCode.EmailNotConfirmed, "Email ünvanınız təsdiqlənməyib. Zəhmət olmasa email-inizi yoxlayın.");
            }

            user.AccessFailedCount = 0;
            user.LockoutEnd = null;
            await _userRepository.UpdateAsync(user); 

            return await _tokenGenerationHelper.GenerateAuthResponseAsync(user);
        }
    }
}
