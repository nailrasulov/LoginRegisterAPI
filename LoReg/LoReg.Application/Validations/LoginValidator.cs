using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;
using LoReg.Application.DTO_s;

namespace LoReg.Application.Validations
{
    public class LoginValidator : AbstractValidator<LoginUserDto>
    {
        public LoginValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email bos gonderilib")
                .EmailAddress().WithMessage("Yanlis email formati");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Sifre bos gonderilib")
                .MinimumLength(6).WithMessage("Sifre Minimum 6 simvol olmalidir");
        }
    }
}
