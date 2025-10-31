using MediatR;
using Task_Management.Application.Interfaces;
using Task_Management.Application.Tasks.Commands.DeleteTask;
// using TaskManagement.Application.Interfaces;

namespace TaskManagement.Application.Tasks.Commands.DeleteTask
{
    public class DeleteTaskCommandHandler : IRequestHandler<DeleteTaskCommand,Unit>
    {
        private readonly ITaskRepository _repo;
        public DeleteTaskCommandHandler(ITaskRepository repo) => _repo = repo;

        public async Task<Unit> Handle(DeleteTaskCommand request, CancellationToken cancellationToken)
        {
            await _repo.DeleteTaskAsync(request.Id);
            return Unit.Value;
        }
    }
}
