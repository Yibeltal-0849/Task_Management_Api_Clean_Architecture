using Microsoft.AspNetCore.Mvc;
using MediatR;
using Task_Management.Application.DTOs;
using Task_Management.Application.Users.Commands.CreateUser;
using Task_Management.Application.Users.Queries.GetAllUsers;
using Task_Management.Application.Users.Queries.GetUserById;
using Task_Management.Application.Users.Commands.UpdateUser;
using Task_Management.Application.Users.Commands.DeleteUser;
using Task_Management.Application.Users.Queries.ValidateUserLogin;


namespace TaskManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IMediator _mediator;
        public UsersController(IMediator mediator) => _mediator = mediator;

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUserDto dto)
        {
            var command = new CreateUserCommand(dto);
            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetById), new { id = result.UserID }, result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetAllUsersQuery());
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _mediator.Send(new GetUserByIdQuery(id));
            if (result == null) return NotFound();
            return Ok(result);
        }

      [HttpPut("{id}")]
public async Task<IActionResult> Update(int id, [FromBody] UpdateUserDto dto)
{
    var resultMessage = await _mediator.Send(new UpdateUserCommand(id, dto));
    return Ok(new { message = resultMessage });
}


        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var resultMessage =await _mediator.Send(new DeleteUserCommand(id));
            return Ok(new { message = resultMessage });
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
