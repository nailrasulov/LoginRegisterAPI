using LoReg.Application.DTO_s;
using LoReg.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoReg.Application.Features.Auth.Common
{
    public interface ITokenGenerationHelper
    {
        Task<AuthResponseDto> GenerateAuthResponseAsync(User user);
    }
}
