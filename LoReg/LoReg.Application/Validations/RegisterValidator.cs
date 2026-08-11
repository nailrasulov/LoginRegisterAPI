using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;
using LoReg.Application.DTO_s;

namespace LoReg.Application.Validations
{
    public class RegisterValidator : AbstractValidator<RegisterUserDto>
    {
        public RegisterValidator()
        {
            RuleFor(x => x.UserName)
                .NotEmpty().WithMessage("Username bos gonderilib")
                .MinimumLength(3).WithMessage("Minimum 3 simvol olmalidir")
                .MaximumLength(20).WithMessage("Maksimum 6 simvol olmalidir");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email bos gonderilib")
                .EmailAddress().WithMessage("Yanlis email formati");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Sifre bos gonderilib")
                .MinimumLength(6).WithMessage("Minimum 6 simvol olmalidir")
                .Matches("[A-Z]").WithMessage("Sifrede en az bir boyuk herf istifade olunmalidir")
                .Matches("[0-9]").WithMessage("Sifrede en az bir reqem olmalidir");
        }
    }
}
