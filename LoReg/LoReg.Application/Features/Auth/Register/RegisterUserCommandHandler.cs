using LoReg.Application.Common;
using LoReg.Application.DTO_s;
using LoReg.Application.Interfaces;
using LoReg.Domain.Entities;
using LoReg.Domain.Exceptions;
using LoReg.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace LoReg.Application.Features.Auth.Register
{
    public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, UserResponseDto>
    {
        private readonly IUserRepository _userRepository;
        private readonly IGenderRepository _genderRepository;
        private readonly IEmailService _emailService;   
        private readonly IPasswordHasher _passwordHasher;
        private readonly FrontendSettings _frontendSettings;
        public RegisterUserCommandHandler(IUserRepository repository, IGenderRepository genderRepository, IPasswordHasher passwordHasher, IEmailService emailService, IOptions<FrontendSettings> frontendSettings)
        {
            _userRepository = repository;
            _genderRepository = genderRepository;
            _passwordHasher = passwordHasher;
            _emailService = emailService;
            _frontendSettings = frontendSettings.Value;
        }

        public async Task<UserResponseDto> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            var existsByEmail = await _userRepository.ExistsByEmailAsync(request.Email);
            if (existsByEmail)
            {
                throw new ResultException(ErrorCode.UserAlreadyExists, $"'{request.Email}' istifadəçi adı artıq mövcuddur.");
            }

            var existsByUsername = await _userRepository.ExistsByUsernameAsync(request.Username);  
            if(existsByUsername)
            {
                throw new ResultException(ErrorCode.UserNameAlreadyExists, $"'{request.Username}' email-i ilə istifadəçi artıq mövcuddur.");
            }

            var gender = await _genderRepository.GetByIdAsync(request.GenderId);
            if(gender == null)
            {
                throw new ResultException(ErrorCode.ValidationError, "Seçilmiş cins dəyəri etibarsızdır.");
            }

            var confirmationToken = GenerateSecureToken();

            var user = new User
            {
                FullName = request.Fullname,
                UserName = request.Username,
                Email = request.Email,
                DateOfBirth = request.DateOfBirth,
                GenderId = request.GenderId,
                Gender = gender, // buna  bax lazimdi ya nece
                PasswordHash = _passwordHasher.HashPassword(request.Password),
                Role = Roles.Patient,
                CreatedAt = DateTime.UtcNow,
                IsActive = true,
                EmailConfirmed = false,
                EmailConfirmationToken = confirmationToken,
                EmailConfirmationTokenExpiresAt = DateTime.UtcNow.AddHours(24)
            };

            await _userRepository.AddAsync(user);

            var encodedToken = HttpUtility.UrlEncode(confirmationToken);
            var confirmationLink = $"{_frontendSettings.BaseUrl}/confirm-email?userId={user.Id}&token={encodedToken}";

            await _emailService.SendEmailConfirmationAsync(user.Email, user.FullName, confirmationLink);

            return UserMapper.ToDto(user);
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
