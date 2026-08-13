using LoReg.Application.DTO_s;
using LoReg.Application.Interfaces;
using LoReg.Domain.Exceptions;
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
        private readonly IIdentityService _identityService;

        public GetMeQueryHandler(IIdentityService identityService)
        {
            _identityService = identityService;
        }

        public async Task<UserResponseDto> Handle(GetMeQuery request, CancellationToken cancellationToken)
        {
            var user = await _identityService.FindByIdAsync(request.UserId);

            if (user is null)
                throw new InvalidCredentialsException();

            return user;
        }
    }
}
