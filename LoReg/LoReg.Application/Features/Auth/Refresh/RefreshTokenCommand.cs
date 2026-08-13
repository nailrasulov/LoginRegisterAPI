using LoReg.Application.DTO_s;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoReg.Application.Features.Auth.Refresh
{
    public record RefreshTokenCommand(string RefreshToken) : IRequest<AuthResponseDto>;
}
