using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LoReg.Application.DTO_s;

namespace LoReg.Application.Interfaces
{
    public interface IAuthService
    {
        Task<UserResponseDto> RegisterAsync(RegisterUserDto dto);

        Task<AuthResponseDto> LoginAsync(LoginUserDto dto);

        Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenRequestDto dto);

        Task LogoutAsync(LogoutRequestDto dto);

        Task<UserResponseDto> GetMeAsync(int userId);
    }
}
