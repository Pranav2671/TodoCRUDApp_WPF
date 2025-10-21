using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TodoCRUDApp.Data;
using TodoCRUDApp.Models;

namespace TodoCRUDApp.Services
{
    public class TodoService : ITodoService
    {
        // Remove the field and create new context for each operation
        public async Task<List<TodoItem>> GetAllTodosAsync()
        {
            using var context = new ApplicationDbContext();
            return await context.TodoItems
                .OrderByDescending(t => t.CreatedDate)
                .ToListAsync();
        }

        public async Task<TodoItem> GetTodoByIdAsync(int id)
        {
            using var context = new ApplicationDbContext();
            return await context.TodoItems.FindAsync(id);
        }

        public async Task AddTodoAsync(TodoItem todo)
        {
            using var context = new ApplicationDbContext();
            await context.TodoItems.AddAsync(todo);
            await context.SaveChangesAsync();
        }

        public async Task UpdateTodoAsync(TodoItem todo)
        {
            using var context = new ApplicationDbContext();
            context.TodoItems.Update(todo);
            await context.SaveChangesAsync();
        }

        public async Task DeleteTodoAsync(int id)
        {
            using var context = new ApplicationDbContext();
            var todo = await context.TodoItems.FindAsync(id);
            if (todo != null)
            {
                context.TodoItems.Remove(todo);
                await context.SaveChangesAsync();
            }
        }
    }
}