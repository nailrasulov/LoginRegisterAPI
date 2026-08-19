using LoReg.Application.DTO_s;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoReg.Application.Features.Admin.CreateDoctor
{
    public record CreateDoctorCommand(
        string FullName,
        DateTime DateOfBirth,
        int GenderId,
        string Username,
        string Email,
        string Password) : IRequest<UserResponseDto>;
}
