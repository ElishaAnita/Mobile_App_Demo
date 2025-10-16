using ToDoAPI.Models;

namespace ToDoAPI.Interfaces
{
    public interface ITodoRepository
    {
        bool DoesItemExist(string id);
        IEnumerable<TodoItem> All { get; }
        TodoItem Find(string id);
        void Insert(TodoItem item);
        void Update(TodoItem item);
        void Delete(string id);
        Task<IEnumerable<TodoItem>> GetPagedAsync(int page, int pageSize);
        Task<IEnumerable<TodoItem>> GetAllAsync();
        Task<TodoItem> GetByIdAsync(string id); // Copilot user suggestion change
        Task InsertAsync(TodoItem item);        // Copilot user suggestion change
        Task UpdateAsync(TodoItem item);        // Copilot user suggestion change
        Task DeleteAsync(string id);            // Copilot user suggestion change
        Task<bool> DoesItemExistAsync(string id); // Copilot user suggestion change
    }
}
