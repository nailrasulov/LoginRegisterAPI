using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoReg.Application.Features.Auth.ResetPassword
{
    public class ResetPasswordCommandValidator : AbstractValidator<ResetPasswordCommand>
    {
        public ResetPasswordCommandValidator()
        {
            RuleFor(x => x.UserId).GreaterThan(0);

            RuleFor(x => x.Token).NotEmpty().WithMessage("Sıfırlama linki etibarsızdır.");

            RuleFor(x => x.NewPassword)
                .NotEmpty().WithMessage("Zəhmət olmasa yeni şifrənizi daxil edin.")
                .MinimumLength(8).WithMessage("Şifrə minimum 8 simvoldan ibarət olmalıdır.")
                .Matches("[A-Z]").WithMessage("Şifrədə ən azı 1 böyük hərf olmalıdır.")
                .Matches("[a-z]").WithMessage("Şifrədə ən azı 1 kiçik hərf olmalıdır.")
                .Matches("[0-9]").WithMessage("Şifrədə ən azı 1 rəqəm olmalıdır.")
                .Matches(@"[@#$!]").WithMessage("Şifrədə ən azı 1 xüsusi simvol (@, #, $, !) olmalıdır.");

            RuleFor(x => x.ConfirmNewPassword)
                .Equal(x => x.NewPassword)
                    .WithMessage("Daxil edilən şifrələr bir-biri ilə üst-üstə düşmür.");
        }
    }
}
