using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoReg.Application.Features.Auth.ConfirmEmail
{
    public record ConfirmEmailCommand(int UserId, string Token) : IRequest;
}
