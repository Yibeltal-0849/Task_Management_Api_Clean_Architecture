using MediatR;
using Task_Management.Application.DTOs.Task;
using System.Collections.Generic;

namespace Task_Management.Application.Tasks.Queries.GetAllTasks
{
    public class GetAllTasksQuery : IRequest<List<TaskDto>> { }
}
