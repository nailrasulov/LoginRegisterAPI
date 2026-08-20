using LoReg.Domain.Exceptions;
using LoReg.Domain.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoReg.Application.Features.Auth.ConfirmEmail
{
    public class ConfirmEmailCommandHandler : IRequestHandler<ConfirmEmailCommand>
    {
        private readonly IUserRepository _userRepository;

        public ConfirmEmailCommandHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task Handle(ConfirmEmailCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(request.UserId);

            if (user == null || user.EmailConfirmationToken != request.Token)
            {
                throw new ResultException(ErrorCode.InvalidConfirmationToken, "Təsdiqləmə linki etibarsızdır və ya vaxtı bitib.");
            }

            if(user.EmailConfirmed)
            {
                throw new ResultException(ErrorCode.EmailAlreadyConfirmed, "Email artıq təsdiqlənib.");
            }

            if (user.EmailConfirmationTokenExpiresAt == null || user.EmailConfirmationTokenExpiresAt<DateTime.UtcNow)
            {
                throw new ResultException(ErrorCode.InvalidConfirmationToken, "Təsdiqləmə linki etibarsızdır və ya vaxtı bitib.");
            }

            user.EmailConfirmed = true;
            user.EmailConfirmationToken = null;
            user.EmailConfirmationTokenExpiresAt = null;

            await _userRepository.UpdateAsync(user);  
        }
    }
}
