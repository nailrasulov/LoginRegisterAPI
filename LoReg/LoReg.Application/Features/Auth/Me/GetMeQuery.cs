using LoReg.Application.DTO_s;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoReg.Application.Features.Auth.Me
{
    public record GetMeQuery(int UserId) : IRequest<UserResponseDto>;
}
