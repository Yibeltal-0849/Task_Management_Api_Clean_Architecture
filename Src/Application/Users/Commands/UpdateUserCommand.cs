using MediatR;
using Task_Management.Application.DTOs;

namespace Task_Management.Application.Users.Commands.UpdateUser
{
    public class UpdateUserCommand : IRequest<string>
    {
        public int UserId { get; set; }
        public UpdateUserDto UpdateUserDto { get; set; }
        public UpdateUserCommand(int id, UpdateUserDto dto) { UserId = id; UpdateUserDto = dto; }
    }
}
