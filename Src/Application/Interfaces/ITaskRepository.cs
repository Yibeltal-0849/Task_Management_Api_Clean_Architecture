using System.Collections.Generic;
using System.Threading.Tasks;
using Task_Management.Domain.Entities;
using DomainTasks = Task_Management.Domain.Entities.Tasks;

namespace Task_Management.Application.Interfaces
{
    public interface ITaskRepository
    {
        Task AddTaskAsync(DomainTasks task);                    
        Task<List<DomainTasks>> GetTasksAsync();               
        Task<DomainTasks?> GetTaskByIdAsync(int id);            
        // Remove this duplicate line: Task<DomainTasks?> GetTaskByIdQuery(int id);            
        Task <string>UpdateTaskAsync(DomainTasks task);                  
        Task <string>DeleteTaskAsync(int id);                    
    }
}