using MediatR;
using AutoMapper;
using Task_Management.Application.Interfaces;
using Task_Management.Application.DTOs.Task;

namespace Task_Management.Application.Tasks.Queries.GetAllTasks
{
    public class GetAllTasksQueryHandler : IRequestHandler<GetAllTasksQuery, List<TaskDto>>
    {
        private readonly ITaskRepository _repo;
        private readonly IMapper _mapper;

        public GetAllTasksQueryHandler(ITaskRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<List<TaskDto>> Handle(GetAllTasksQuery request, CancellationToken cancellationToken)
        {
            var tasks = await _repo.GetTasksAsync();
            return _mapper.Map<List<TaskDto>>(tasks);
        }
    }
}
