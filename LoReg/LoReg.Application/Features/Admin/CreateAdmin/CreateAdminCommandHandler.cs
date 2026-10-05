using LoReg.Application.Common;
using LoReg.Application.DTO_s;
using LoReg.Application.Interfaces;
using LoReg.Domain.Entities;
using LoReg.Domain.Exceptions;
using LoReg.Domain.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoReg.Application.Features.Admin.CreateAdmin
{
    public class CreateAdminCommandHandler : IRequestHandler<CreateAdminCommand, UserResponseDto>
    {
        private readonly IUserRepository _userRepository;
        private readonly IGenderRepository _genderRepository;
        private readonly IPasswordHasher _passwordHasher;

        public CreateAdminCommandHandler(IUserRepository userRepository, IGenderRepository genderRepository, IPasswordHasher passwordHasher)
        {
            _userRepository = userRepository;
            _genderRepository = genderRepository;
            _passwordHasher = passwordHasher;
        }

        public async Task<UserResponseDto> Handle(CreateAdminCommand request, CancellationToken cancellationToken)
        {
            var existsByUsername = await _userRepository.ExistsByUsernameAsync(request.Username);
            if (existsByUsername)
            {
                throw new ResultException(ErrorCode.UserNameAlreadyExists, $"'{request.Username}' istifadəçi adı artıq istifadə olunub.");
            }

            var existsByEmail = await _userRepository.ExistsByEmailAsync(request.Email);
            if (existsByEmail)
            {
                throw new ResultException(ErrorCode.UserAlreadyExists, $"'{request.Email}' email-i ilə istifadəçi artıq mövcuddur.");

            }

            var gender = await _genderRepository.GetByIdAsync(request.GenderId);
            if (gender == null)
                throw new ResultException(ErrorCode.ValidationError, "Seçilmiş cins dəyəri etibarsızdır.");

            var user = new User
            {
                FullName = request.FullName,
                UserName = request.Username,
                Email = request.Email,
                PasswordHash = _passwordHasher.HashPassword(request.Password),
                GenderId = request.GenderId,
                Gender = gender,
                DateOfBirth = DateTime.SpecifyKind(request.DateOfBirth, DateTimeKind.Utc),
                Role = Roles.Admin,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            await _userRepository.AddAsync(user);
            return UserMapper.ToDto(user);
        }
    }
}
