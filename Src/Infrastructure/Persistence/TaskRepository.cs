using System.Data;
using Microsoft.Data.SqlClient;
using Task_Management.Domain.Entities;
using Task_Management.Persistence.Data;
using Task_Management.Application.Interfaces;

namespace Task_Management.Infrastructure.Persistence
{
    public class TaskRepository : ITaskRepository
    {
        private readonly DbHelper _db;
        public TaskRepository(DbHelper db) => _db = db;

        public async Task AddTaskAsync(Tasks task)
        {
            using var conn = _db.GetConnection();
            using var cmd = new SqlCommand("InsertTask", conn) { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.AddWithValue("@Title", task.Title);
            cmd.Parameters.AddWithValue("@Description", task.Description);
            cmd.Parameters.AddWithValue("@CreatedBy", task.CreatedBy);
            cmd.Parameters.AddWithValue("@AssignedTo", (object?)task.AssignedTo ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Status", task.Status);
            cmd.Parameters.AddWithValue("@CreatedDate", task.CreatedDate);
            cmd.Parameters.AddWithValue("@DueDate", (object?)task.DueDate ?? DBNull.Value);

            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task<List<Tasks>> GetTasksAsync()
        {
            var tasks = new List<Tasks>();
            using var conn = _db.GetConnection();
            var cmd = new SqlCommand("SELECT * FROM vw_AllTasks", conn);
            await conn.OpenAsync();

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                tasks.Add(new Tasks
                {
                    TaskID = (int)reader["TaskId"],
                    Title = reader["Title"].ToString()!,
                    Description = reader["Description"].ToString()!,
                    CreatedBy = (int)reader["CreatedBy"],
                    AssignedTo = reader["AssignedTo"] != DBNull.Value ? (int?)reader["AssignedTo"] : null,
                    Status = reader["Status"].ToString()!,
                    CreatedDate = (DateTime)reader["CreatedDate"],
                    DueDate = reader["DueDate"] != DBNull.Value ? (DateTime?)reader["DueDate"] : null
                });
            }
            return tasks;
        }

        public async Task<Tasks?> GetTaskByIdAsync(int id)
        {
            using var conn = _db.GetConnection();
            using var cmd = new SqlCommand("GetTaskById", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@TaskId", id);

            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new Tasks
                {
                    TaskID = (int)reader["TaskId"],
                    Title = reader["Title"].ToString()!,
                    Description = reader["Description"].ToString()!,
                    CreatedBy = (int)reader["CreatedBy"],
                    AssignedTo = reader["AssignedTo"] != DBNull.Value ? (int?)reader["AssignedTo"] : null,
                    Status = reader["Status"].ToString()!,
                    CreatedDate = (DateTime)reader["CreatedDate"],
                    DueDate = reader["DueDate"] != DBNull.Value ? (DateTime?)reader["DueDate"] : null
                };
            }
            return null;
        }

        public async Task<string> UpdateTaskAsync(Tasks task)
        {
            using var conn = _db.GetConnection();
            using var cmd = new SqlCommand("UpdateTask", conn) { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.AddWithValue("@TaskId", task.TaskID);
            cmd.Parameters.AddWithValue("@Title", task.Title);
            cmd.Parameters.AddWithValue("@Description", task.Description);
            cmd.Parameters.AddWithValue("@CreatedBy", task.CreatedBy);
            cmd.Parameters.AddWithValue("@AssignedTo", (object?)task.AssignedTo ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Status", task.Status);
            cmd.Parameters.AddWithValue("@CreatedDate", task.CreatedDate);
            cmd.Parameters.AddWithValue("@DueDate", (object?)task.DueDate ?? DBNull.Value);

            await conn.OpenAsync();
            var rowsAffected=await cmd.ExecuteNonQueryAsync();
           return rowsAffected > 0 ? "Task updated successfully." : "No task found with the given ID.";
}

        

        public async Task<string> DeleteTaskAsync(int id)
        {
            using var conn = _db.GetConnection();
            using var cmd = new SqlCommand("DeleteTask", conn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@TaskID", id);
            await conn.OpenAsync();
            int rowsAffected= await cmd.ExecuteNonQueryAsync();
            return rowsAffected > 0 ? "Task deleted successfully." : "No task found with the given ID.";
        }
    }
}
