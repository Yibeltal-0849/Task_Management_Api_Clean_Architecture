using MediatR;
using Task_Management.Application.DTOs.Task;

namespace Task_Management.Application.Tasks.Queries.GetTaskById
{
    public class GetTaskByIdQuery : IRequest<TaskDto?>
    {
        public int Id { get; }
        public GetTaskByIdQuery(int id) => Id = id;
    }
}