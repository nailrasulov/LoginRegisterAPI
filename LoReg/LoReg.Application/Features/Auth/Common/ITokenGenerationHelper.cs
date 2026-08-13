using LoReg.Application.DTO_s;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoReg.Application.Features.Auth.Common
{
    public interface ITokenGenerationHelper
    {
        Task<AuthResponseDto> GenerateAuthResponseAsync(UserResponseDto user);
    }
}
