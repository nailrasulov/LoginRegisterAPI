using LoReg.Application.Interfaces;
using LoReg.Domain.Exceptions;
using LoReg.Domain.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoReg.Application.Features.Auth.ResetPassword
{
    public class ResetPasswordCommandHandler : IRequestHandler<ResetPasswordCommand>
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;

        public ResetPasswordCommandHandler(IUserRepository userRepository, IPasswordHasher passwordHasher)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
        }

        public async Task Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(request.UserId);
            
            if (user == null || user.PasswordResetToken != request.Token)
            {
                throw new ResultException(ErrorCode.InvalidResetToken, "Şifrə sıfırlama linki etibarsızdır və ya vaxtı bitib.");
            }

            if (user.PasswordResetTokenExpiresAt == null || user.PasswordResetTokenExpiresAt<DateTime.UtcNow)
            {
                throw new ResultException(ErrorCode.InvalidResetToken, "Şifrə sıfırlama linki etibarsızdır və ya vaxtı bitib.");
            }

            user.PasswordHash = _passwordHasher.HashPassword(request.NewPassword);
            user.PasswordResetToken = null;
            user.PasswordResetTokenExpiresAt = null;

            await _userRepository.UpdateAsync(user);
        }
    }
}
