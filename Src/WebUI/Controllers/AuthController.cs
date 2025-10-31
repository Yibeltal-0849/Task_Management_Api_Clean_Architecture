using Microsoft.AspNetCore.Mvc;
using MediatR;
using Task_Management.Application.Users.Queries.ValidateUserLogin;
using Task_Management.Application.DTOs;

namespace Task_Management.WebUI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AuthController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Send login query to MediatR handler (CQRS)
            var result = await _mediator.Send(new ValidateUserLoginQuery(dto.Email, dto.Password));

            if (result == null)
                return Unauthorized(new { message = "Invalid email or password" });

            return Ok(new
            {
                message = "Login successful",
                user = result
            });
        }
    }
}
