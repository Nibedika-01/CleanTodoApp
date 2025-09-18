using Application.Interfaces;
using Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class TodoRepository : ITodoRepository
    {
        private static readonly List<TodoItem> _todos = new();

        public async Task AddAsync(TodoItem todo)
        {
            _todos.Add(todo);
            await Task.CompletedTask;
        }

        public async Task<List<TodoItem>> GetAllAsync()
        {
            return await Task.FromResult(_todos);
        }
    }
}