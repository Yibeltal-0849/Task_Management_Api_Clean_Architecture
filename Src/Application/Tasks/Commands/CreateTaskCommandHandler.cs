using MediatR;
using AutoMapper;
using Task_Management.Application.Interfaces;
using Task_Management.Application.DTOs.Task;
using Task_Management.Domain.Entities; // brings in Tasks entity
using System.Threading;
using System.Threading.Tasks;
using DomainTasks = Task_Management.Domain.Entities.Tasks;


namespace Task_Management.Application.Tasks.Commands.CreateTask
{
    public class CreateTaskCommandHandler : IRequestHandler<CreateTaskCommand, TaskDto>
    {
        private readonly ITaskRepository _repo;
        private readonly IMapper _mapper;

        public CreateTaskCommandHandler(ITaskRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<TaskDto> Handle(CreateTaskCommand request, CancellationToken cancellationToken)
        {
            // ✅ Map to Tasks (your entity), not Task
            var entity = _mapper.Map<DomainTasks>(request.CreateTaskDto);
            entity.CreatedDate = DateTime.Now;

            await _repo.AddTaskAsync(entity);

            return _mapper.Map<TaskDto>(entity);
        }
    }
}
