using LoReg.Application.Common;
using LoReg.Application.Interfaces;
using LoReg.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace LoReg.Application.Features.Auth.ResendConfirmation
{
    public class ResendConfirmationCommandHandler : IRequestHandler<ResendConfirmationCommand>
    {
        private readonly IUserRepository _userRepository;
        private readonly IEmailService _emailService;
        private readonly FrontendSettings _frontendSettings;
        public ResendConfirmationCommandHandler(IUserRepository userRepository, IEmailService emailService, IOptions<FrontendSettings> frontendSettings)
        {
            _userRepository = userRepository;
            _emailService = emailService;
            _frontendSettings = frontendSettings.Value;
        }

        public async Task Handle(ResendConfirmationCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByEmailAsync(request.Email);

            if (user == null || user.EmailConfirmed)
            {
                return;
            }

            var confirmationToken = GenerateSecureToken();

            user.EmailConfirmationToken = confirmationToken;
            user.EmailConfirmationTokenExpiresAt = DateTime.UtcNow.AddHours(24);
            await _userRepository.UpdateAsync(user);

            var encodedToken = HttpUtility.UrlEncode(confirmationToken);
            var confirmationLink = $"{_frontendSettings.BaseUrl}/confirm-email?userId={user.Id}&token={encodedToken}";

            await _emailService.SendEmailConfirmationAsync(user.Email, user.FullName, confirmationLink);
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
