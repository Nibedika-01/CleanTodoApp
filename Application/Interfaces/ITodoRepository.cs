using Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface ITodoRepository
    {
        Task AddAsync(TodoItem todo);
        Task<List<TodoItem>> GetAllAsync();
    }
}