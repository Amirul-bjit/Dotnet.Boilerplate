using EnterpriseBackend.Application.DTOs;
using EnterpriseBackend.Domain.Entities;

namespace EnterpriseBackend.Application.Interfaces;

public interface ITodoService
{
    Task<IEnumerable<TodoDto>> GetAllTodosAsync();
    Task<TodoDto?> GetTodoByIdAsync(Guid id);
    Task<TodoDto> CreateTodoAsync(CreateTodoDto createTodoDto, Guid userId);
    Task<TodoDto?> UpdateTodoAsync(Guid id, UpdateTodoDto updateTodoDto, Guid userId);
    Task<bool> DeleteTodoAsync(Guid id, Guid userId);
}