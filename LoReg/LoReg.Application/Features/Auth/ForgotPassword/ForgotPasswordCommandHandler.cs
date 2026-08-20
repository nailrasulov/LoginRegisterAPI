using LoReg.Application.Common;
using LoReg.Application.Interfaces;
using LoReg.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace LoReg.Application.Features.Auth.ForgotPassword
{
    public class ForgotPasswordCommandHandler : IRequestHandler<ForgotPasswordCommand>
    {
        private readonly IEmailService _emailService;
        private readonly IUserRepository _userRepository;
        private readonly FrontendSettings _frontendSettings;

        public ForgotPasswordCommandHandler(IEmailService emailService, IUserRepository userRepository, IOptions<FrontendSettings> frontendSettings)
        {
            _emailService = emailService;
            _userRepository = userRepository;
            _frontendSettings = frontendSettings.Value;
        }

        public async Task Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByEmailAsync(request.Email);

            if(user == null)
            {
                return;
            }

            var token = GenerateSecureToken();

            user.PasswordResetToken = token;
            user.PasswordResetTokenExpiresAt = DateTime.UtcNow.AddMinutes(15);

            await _userRepository.UpdateAsync(user);

            var encodedToken = HttpUtility.UrlEncode(token);
            var resetlink = $"{_frontendSettings.BaseUrl}/reset-password?userId={user.Id}&token={encodedToken};";

            await _emailService.SendPasswordResetEmailAsync(user.Email, user.FullName, resetlink);
        }

        private static string GenerateSecureToken()
        {
            var bytes = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(bytes);
            return Convert.ToBase64String(bytes);
        }
    }
}
