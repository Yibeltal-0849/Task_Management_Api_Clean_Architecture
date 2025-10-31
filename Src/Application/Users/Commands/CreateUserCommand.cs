using MediatR;
using Task_Management.Application.DTOs;

namespace Task_Management.Application.Users.Commands.CreateUser
{
    public class CreateUserCommand : IRequest<UserDto>
    {
        public CreateUserDto CreateUserDto { get; set; }
        public CreateUserCommand(CreateUserDto dto) => CreateUserDto = dto;
    }
}
