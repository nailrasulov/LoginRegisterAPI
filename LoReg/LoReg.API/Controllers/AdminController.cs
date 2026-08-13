using LoReg.Application.Features.Admin.CreateAdmin;
using LoReg.Application.Features.Admin.CreateDoctor;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LoReg.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AdminController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("doctors")]
        public async Task<IActionResult> CreateDoctor(CreateDoctorCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpPost("admins")]
        public async Task<IActionResult> CreateAdmin(CreateAdminCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }
    }
}
