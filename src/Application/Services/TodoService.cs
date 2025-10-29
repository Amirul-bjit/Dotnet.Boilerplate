using EnterpriseBackend.Application.DTOs;
using EnterpriseBackend.Application.Interfaces;
using EnterpriseBackend.Domain.Entities;

namespace EnterpriseBackend.Application.Services;

public class TodoService : ITodoService
{
    private readonly IRepository<Todo> _todoRepository;

    public TodoService(IRepository<Todo> todoRepository)
    {
        _todoRepository = todoRepository;
    }

    public async Task<IEnumerable<TodoDto>> GetAllTodosAsync()
    {
        var todos = await _todoRepository.GetAllAsync();
        return todos.Select(MapToDto);
    }

    public async Task<TodoDto?> GetTodoByIdAsync(Guid id)
    {
        var todo = await _todoRepository.GetByIdAsync(id);
        return todo != null ? MapToDto(todo) : null;
    }

    public async Task<TodoDto> CreateTodoAsync(CreateTodoDto createTodoDto, Guid userId)
    {
        var todo = new Todo
        {
            Id = Guid.NewGuid(),
            Title = createTodoDto.Title,
            Description = createTodoDto.Description,
            CreatedBy = userId,
            CreatedAt = DateTime.UtcNow
        };

        var createdTodo = await _todoRepository.AddAsync(todo);
        return MapToDto(createdTodo);
    }

    public async Task<TodoDto?> UpdateTodoAsync(Guid id, UpdateTodoDto updateTodoDto, Guid userId)
    {
        var todo = await _todoRepository.GetByIdAsync(id);
        if (todo == null) return null;

        todo.Title = updateTodoDto.Title;
        todo.Description = updateTodoDto.Description;
        todo.UpdatedBy = userId;
        todo.UpdatedAt = DateTime.UtcNow;

        var updatedTodo = await _todoRepository.UpdateAsync(todo);
        return MapToDto(updatedTodo);
    }

    public async Task<bool> DeleteTodoAsync(Guid id, Guid userId)
    {
        var todo = await _todoRepository.GetByIdAsync(id);
        if (todo == null) return false;

        await _todoRepository.DeleteAsync(id);
        return true;
    }

    private static TodoDto MapToDto(Todo todo)
    {
        return new TodoDto
        {
            Id = todo.Id,
            Title = todo.Title,
            Description = todo.Description,
            CreatedAt = todo.CreatedAt,
            UpdatedAt = todo.UpdatedAt
        };
    }
}