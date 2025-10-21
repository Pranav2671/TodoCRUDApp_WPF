using System.Collections.Generic;
using System.Threading.Tasks;
using TodoCRUDApp.Models;

namespace TodoCRUDApp.Services
{
    public interface ITodoService
    {
        Task<List<TodoItem>> GetAllTodosAsync();
        Task<TodoItem> GetTodoByIdAsync(int id);
        Task AddTodoAsync(TodoItem todo);
        Task UpdateTodoAsync(TodoItem todo);
        Task DeleteTodoAsync(int id);
    }
}