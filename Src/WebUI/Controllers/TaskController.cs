using Microsoft.AspNetCore.Mvc;
using MediatR;
using Task_Management.Application.DTOs.Task;
using Task_Management.Application.Tasks.Commands.CreateTask;
using Task_Management.Application.Tasks.Queries.GetAllTasks;
using Task_Management.Application.Tasks.Queries.GetTaskById;
using Task_Management.Application.Tasks.Commands.UpdateTask;
using Task_Management.Application.Tasks.Commands.DeleteTask;

namespace TaskManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly IMediator _mediator;
        public TasksController(IMediator mediator) => _mediator = mediator;

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTaskDto dto)
        {
            var result = await _mediator.Send(new CreateTaskCommand(dto));
            return CreatedAtAction(nameof(GetById), new { id = result.TaskID }, result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetAllTasksQuery());
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _mediator.Send(new GetTaskByIdQuery(id));
            if (result == null) return NotFound("Task not found.");
            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateTaskDto dto)
        {
            if (id != dto.TaskID) return BadRequest("Task ID mismatch.");
          var resultMessage = await _mediator.Send(new UpdateTaskCommand(dto));
            return Ok(new { message = resultMessage });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
           var resultMessage= await _mediator.Send(new DeleteTaskCommand(id));
            return Ok(new { message = resultMessage });
        }
    }
}
