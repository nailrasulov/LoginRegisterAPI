using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoReg.Application.Features.Auth.ResendConfirmation
{
    public class ResendConfirmationCommandValidator : AbstractValidator<ResendConfirmationCommand>
    {
        public ResendConfirmationCommandValidator()
        {
            RuleFor(x => x.Email).NotEmpty().WithMessage("Zəhmət olmasa e-poçt ünvanınızı daxil edin.")
                                 .EmailAddress().WithMessage("E-poçt ünvanı formatı yanlışdır.");
        }
    }
}
