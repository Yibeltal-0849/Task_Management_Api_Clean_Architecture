using MediatR;

namespace Task_Management.Application.Users.Commands.DeleteUser
{
    public class DeleteUserCommand : IRequest<string>
    {
        public int UserId { get; set; }
        public DeleteUserCommand(int id) { UserId = id; }
    }
}
