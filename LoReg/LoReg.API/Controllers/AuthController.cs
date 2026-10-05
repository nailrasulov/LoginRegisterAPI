using System.Security.Claims;
using LoReg.Application.Common;
using LoReg.Application.DTO_s;
using LoReg.Application.Features.Auth.ConfirmEmail;
using LoReg.Application.Features.Auth.ForgotPassword;
using LoReg.Application.Features.Auth.Login;
using LoReg.Application.Features.Auth.Logout;
using LoReg.Application.Features.Auth.Me;
using LoReg.Application.Features.Auth.Refresh;
using LoReg.Application.Features.Auth.Register;
using LoReg.Application.Features.Auth.ResendConfirmation;
using LoReg.Application.Features.Auth.ResetPassword;
using LoReg.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LoReg.API.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AuthController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterUserCommand command)
        {
            var result = await _mediator.Send(command); 
            return Ok(BaseResponse<UserResponseDto>.SuccessResponse(result));
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginUserCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(BaseResponse<AuthResponseDto>.SuccessResponse(result));
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh(RefreshTokenCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(BaseResponse<AuthResponseDto>.SuccessResponse(result));
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout(LogoutCommand command)
        {
            await _mediator.Send(command);
            return Ok(BaseResponse.SuccessResponse("Sistemdən uğurla çıxış edildi."));
        }

        [Authorize]
        [HttpGet("me")]
        public async Task<IActionResult> Me()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (userIdClaim==null || !int.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized();
            }

            var result = await _mediator.Send(new GetMeQuery(userId));
            return Ok(BaseResponse<UserResponseDto>.SuccessResponse(result));
        }

        [HttpPost("confirm-email")]
        public async Task<IActionResult> ConfirmEmail(ConfirmEmailCommand command)
        {
            await _mediator.Send(command);
            return Ok(BaseResponse.SuccessResponse("Email ünvanınız uğurla təsdiqləndi."));
        }

        [HttpPost("resend-confirmation")]
        public async Task<IActionResult> ResendConfirmation(ResendConfirmationCommand command)
        {
            await _mediator.Send(command);
            return Ok(BaseResponse.SuccessResponse("Əgər bu email ünvanı sistemdə mövcuddursa və təsdiqlənməyibsə, yeni link göndərildi."));

        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordCommand command)
        {
            await _mediator.Send(command);
            return Ok(BaseResponse.SuccessResponse("Əgər bu email ünvanı sistemdə mövcuddursa, sıfırlama linki göndərildi."));
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword(ResetPasswordCommand command)
        {
            await _mediator.Send(command);
            return Ok(BaseResponse.SuccessResponse("Şifrəniz uğurla sıfırlandı."));
        }
    }
}
