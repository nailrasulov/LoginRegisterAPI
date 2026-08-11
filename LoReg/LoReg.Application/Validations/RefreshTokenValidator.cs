using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;
using LoReg.Application.DTO_s;

namespace LoReg.Application.Validations
{
    public class RefreshTokenValidator : AbstractValidator<RefreshTokenRequestDto>
    {
        public RefreshTokenValidator()
        {
            RuleFor(x=>x.RefreshToken).NotEmpty().WithMessage("Refresh token bos gonderilib");
        }
    }
}
