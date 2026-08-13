using LoReg.Application.Common;
using LoReg.Application.DTO_s;
using LoReg.Application.Interfaces;
using LoReg.Domain.Entities;
using LoReg.Domain.Exceptions;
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
        private readonly IIdentityService _identityService;

        public RegisterUserCommandHandler(IIdentityService identityService)
        {
            _identityService = identityService;
        }

        public async Task<UserResponseDto> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            var createRequest = new CreateUserRequest
            {
                FullName = request.Fullname,
                DateOfBirth = request.DateOfBirth,
                Gender = request.Gender,
                Username = request.Username,
                Password = request.Password,
                Role = Roles.Patient
            };

            var result = await _identityService.CreateUserAsync(createRequest);

            if(!result.Succeeded)
            {
                if(result.DuplicateUsername)
                {
                    throw new UsernameAlreadyExistsException(request.Username);
                }
                throw new ArgumentException(string.Join("; ", result.Errors)); 
            }

            var user = await _identityService.FindByIdAsync(result.UserId);

            return user!;
        }
    }
}
