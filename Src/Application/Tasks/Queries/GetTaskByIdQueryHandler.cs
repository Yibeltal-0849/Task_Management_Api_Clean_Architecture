using MediatR;
using Task_Management.Application.DTOs.Task;
using Task_Management.Application.Interfaces;
using AutoMapper;
using DomainTasks = Task_Management.Domain.Entities.Tasks;

namespace Task_Management.Application.Tasks.Queries.GetTaskById
{
    public class GetTaskByIdQueryHandler : IRequestHandler<GetTaskByIdQuery, TaskDto?>
    {
        private readonly ITaskRepository _taskRepository;
        private readonly IMapper _mapper;

        public GetTaskByIdQueryHandler(ITaskRepository taskRepository, IMapper mapper)
        {
            _taskRepository = taskRepository;
            _mapper = mapper;
        }

        public async Task<TaskDto?> Handle(GetTaskByIdQuery request, CancellationToken cancellationToken)
        {
            var task = await _taskRepository.GetTaskByIdAsync(request.Id); // ✅ Use GetTaskByIdAsync with Id
            if (task == null)
                return null; // Or throw exception: throw new NotFoundException(nameof(DomainTasks), request.Id);

            return _mapper.Map<TaskDto>(task);
        }
    }
}