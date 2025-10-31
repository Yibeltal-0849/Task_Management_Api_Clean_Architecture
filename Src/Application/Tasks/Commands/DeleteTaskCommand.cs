using MediatR;

namespace Task_Management.Application.Tasks.Commands.DeleteTask
{
    public class DeleteTaskCommand : IRequest<string>
    {
        public int Id { get; }
        public DeleteTaskCommand(int id) => Id = id;
    }
}
