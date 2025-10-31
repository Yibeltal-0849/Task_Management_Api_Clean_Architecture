using MediatR;
using Task_Management.Application.DTOs.Task;

namespace Task_Management.Application.Tasks.Commands.CreateTask
{
    public class CreateTaskCommand : IRequest<TaskDto>
    {
        public CreateTaskDto CreateTaskDto { get; }
        public CreateTaskCommand(CreateTaskDto dto) => CreateTaskDto = dto;
    }
}
