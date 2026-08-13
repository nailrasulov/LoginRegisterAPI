using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoReg.Application.Features.Auth.Register
{
    public class RegisterUserCommandValidator : AbstractValidator<RegisterUserCommand>
    {
        public RegisterUserCommandValidator()
        {
            RuleFor(x => x.Fullname)
                .NotEmpty().WithMessage("Zəhmət olmasa ad və soyadınızı daxil edin.")
                .Matches(@"^[a-zA-ZəƏüÜöÖğĞıİşŞçÇ\s]+$").WithMessage("Ad və soyad yalnız hərflərdən ibarət olmalıdır.");

            RuleFor(x => x.DateOfBirth)
                .NotEmpty().WithMessage("Zəhmət olmasa doğum tarixinizi seçin.")
                .LessThan(DateTime.UtcNow.Date).WithMessage("Doğum tarixi gələcək tarix ola bilməz.");

            RuleFor(x => x.Gender)
                .NotEmpty().WithMessage("Zəhmət olmasa cinsinizi seçin.")  
                .Must(g=> g is "Kişi" or "Qadın").WithMessage("Cins yalnız 'Kişi' və ya 'Qadın' ola bilər.");

            RuleFor(x => x.Username)
                .NotEmpty().WithMessage("Zəhmət olmasa istifadəçi adınızı daxil edin.")
                .MinimumLength(3).WithMessage("İstifadəçi adı minimum 3 xarakter olmalıdır.")
                .Matches(@"^[a-zA-Z0-9_]+$").WithMessage("İstifadəçi adında xüsusi simvollar və ya boşluq istifadə edilə bilməz.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Zəhmət olmasa şifrənizi daxil edin.")
                .MinimumLength(8).WithMessage("Şifrə minimum 8 simvoldan ibarət olmalıdır.")
                .Matches("[A-Z]").WithMessage("Şifrədə ən azı 1 böyük hərf olmalıdır.")
                .Matches("[a-z]").WithMessage("Şifrədə ən azı 1 kiçik hərf olmalıdır.")
                .Matches("[0-9]").WithMessage("Şifrədə ən azı 1 rəqəm olmalıdır.")
                .Matches(@"[@#$!]").WithMessage("Şifrədə ən azı 1 xüsusi simvol (@, #, $, !) olmalıdır.");

            RuleFor(x => x.ConfirmPassword)
                .NotEmpty().WithMessage("Zəhmət olmasa şifrənizi təsdiqləyin.")
                .Equal(x => x.Password).WithMessage("Daxil edilən şifrələr bir-biri ilə üst-üstə düşmür.");  
        }
    }
}
