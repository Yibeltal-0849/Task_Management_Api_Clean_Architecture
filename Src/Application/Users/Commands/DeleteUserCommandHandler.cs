using MediatR;
using Task_Management.Application.Interfaces;

namespace Task_Management.Application.Users.Commands.DeleteUser
{
    public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand,string>
    {
        private readonly IUserRepository _repo;
        public DeleteUserCommandHandler(IUserRepository repo) => _repo = repo;

        public async Task<string> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
        {
          return await _repo.DeleteUserAsync(request.UserId);
        }
    }
}
