using MediatR;
using Task_Management.Application.Interfaces;
using Task_Management.Application.Tasks.Commands.DeleteTask;
// using TaskManagement.Application.Interfaces;

namespace TaskManagement.Application.Tasks.Commands.DeleteTask
{
    public class DeleteTaskCommandHandler : IRequestHandler<DeleteTaskCommand,string>
    {
        private readonly ITaskRepository _repo;
        public DeleteTaskCommandHandler(ITaskRepository repo) => _repo = repo;

        public async Task<string> Handle(DeleteTaskCommand request, CancellationToken cancellationToken)
        {
          return  await _repo.DeleteTaskAsync(request.Id);
            
        }
    }
}
