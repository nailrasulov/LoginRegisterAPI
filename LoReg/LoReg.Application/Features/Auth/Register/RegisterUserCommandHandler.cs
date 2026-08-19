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

namespace LoReg.Application.Features.Auth.Register
{
    public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, UserResponseDto>
    {
        private readonly IUserRepository _userRepository;
        private readonly IGenderRepository _genderRepository;
        private readonly IPasswordHasher _passwordHasher;
        public RegisterUserCommandHandler(IUserRepository repository, IGenderRepository genderRepository, IPasswordHasher passwordHasher)
        {
            _userRepository = repository;
            _genderRepository = genderRepository;
            _passwordHasher = passwordHasher;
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

            var user = new User
            {
                FullName = request.Fullname,
                UserName = request.Username,
                Email = request.Email,
                DateOfBirth = DateTime.SpecifyKind(request.DateOfBirth, DateTimeKind.Utc),
                GenderId = request.GenderId,
                Gender = gender,
                PasswordHash = _passwordHasher.HashPassword(request.Password),
                Role = Roles.Patient,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            await _userRepository.AddAsync(user);   
            
            return UserMapper.ToDto(user);
        }
    }
}
