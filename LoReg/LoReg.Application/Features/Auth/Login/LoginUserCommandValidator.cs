using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoReg.Application.Features.Auth.Login
{
    public class LoginUserCommandValidator : AbstractValidator<LoginUserCommand>
    {
        public LoginUserCommandValidator()
        {
            RuleFor(x => x.Username)
                .NotEmpty().WithMessage("Zəhmət olmasa istifadəçi adını daxil edin.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Zəhmət olmasa şifrəni daxil edin.");
        }
    }
}
