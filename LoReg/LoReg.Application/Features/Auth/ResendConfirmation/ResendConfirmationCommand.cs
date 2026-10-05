using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoReg.Application.Features.Auth.ResendConfirmation
{
    public record ResendConfirmationCommand(string Email) : IRequest;
}
