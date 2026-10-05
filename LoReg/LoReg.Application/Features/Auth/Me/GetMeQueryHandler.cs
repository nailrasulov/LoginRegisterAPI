using LoReg.Application.Common;
using LoReg.Application.DTO_s;
using LoReg.Application.Interfaces;
using LoReg.Domain.Exceptions;
using LoReg.Domain.Repositories;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace LoReg.Application.Features.Auth.Me
{
    public class GetMeQueryHandler : IRequestHandler<GetMeQuery, UserResponseDto>
    {
        private readonly  IUserRepository _userRepository;

        public GetMeQueryHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<UserResponseDto> Handle(GetMeQuery request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(request.UserId);

            if (user == null)
                throw new ResultException(ErrorCode.InvalidCredentials, "İstifadəçi tapılmadı.");

            return UserMapper.ToDto(user);
        }
    }
}
