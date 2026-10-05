using LoReg.Application.DTO_s;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace LoReg.Application.Features.Auth.Register
{
    public record RegisterUserCommand(
        string Fullname,
        DateTime DateOfBirth,
        int GenderId,
        string Username,
        string Email,
        string Password,
        string ConfirmPassword) : IRequest<UserResponseDto>;
}
