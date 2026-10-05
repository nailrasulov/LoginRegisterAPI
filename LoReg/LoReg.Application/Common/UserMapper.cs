using LoReg.Application.DTO_s;
using LoReg.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoReg.Application.Common
{
    public static class UserMapper
    {
        public static UserResponseDto ToDto(User user) => new()
        {
            Id = user.Id,
            FullName = user.FullName,
            Username = user.UserName,
            Email = user.Email,
            DateOfBirth = user.DateOfBirth,
            Role = user.Role,
            Gender = user.Gender.Name
        };
    }
}
