using MediatR;
using Task_Management.Application.DTOs.Task;

namespace Task_Management.Application.Tasks.Commands.UpdateTask
{
    public class UpdateTaskCommand : IRequest<string>  // ✅ must match handler
    {
        public UpdateTaskDto UpdateTaskDto { get; }

        public UpdateTaskCommand(UpdateTaskDto dto)
        {
            UpdateTaskDto = dto;
        }
    }
}
