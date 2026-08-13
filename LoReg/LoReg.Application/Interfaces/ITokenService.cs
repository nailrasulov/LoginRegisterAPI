using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LoReg.Application.DTO_s;
using LoReg.Domain.Entities;

namespace LoReg.Application.Interfaces
{
    public interface ITokenService
    {
        string GenerateAccessToken(int userId, string username, string fullName, string role);
        string GenerateRefreshToken();

    }
}
