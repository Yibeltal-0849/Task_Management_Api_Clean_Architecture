using MediatR;
using AutoMapper;
using Task_Management.Application.Interfaces;
using DomainTasks = Task_Management.Domain.Entities.Tasks;

namespace Task_Management.Application.Tasks.Commands.UpdateTask
{
    public class UpdateTaskCommandHandler : IRequestHandler<UpdateTaskCommand, Unit>
    {
        private readonly ITaskRepository _repo;
        private readonly IMapper _mapper;

        public UpdateTaskCommandHandler(ITaskRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<Unit> Handle(UpdateTaskCommand request, CancellationToken cancellationToken)
        {
            var entity = _mapper.Map<DomainTasks>(request.UpdateTaskDto);
            await _repo.UpdateTaskAsync(entity);
            return Unit.Value;
        }
    }
}
