using ToDoAPI.Interfaces;
using ToDoAPI.Models;

namespace ToDoAPI.Services
{
    public class TodoRepository : ITodoRepository
    {
        private readonly List<TodoItem> _items = new List<TodoItem>();

        public IEnumerable<TodoItem> All => _items;

        public TodoItem Find(string id) => _items.FirstOrDefault(x => x.ID == id);

        public void Insert(TodoItem item) => _items.Add(item);

        public void Update(TodoItem item)
        {
            var index = _items.FindIndex(x => x.ID == item.ID);
            if (index >= 0)
                _items[index] = item;
        }

        public void Delete(string id)
        {
            var item = _items.FirstOrDefault(x => x.ID == id);
            if (item != null)
                _items.Remove(item);
        }

        public bool DoesItemExist(string id) => _items.Any(x => x.ID == id);

        public Task<IEnumerable<TodoItem>> GetPagedAsync(int page, int pageSize)
        {
            var paged = _items.Skip((page - 1) * pageSize).Take(pageSize);
            return Task.FromResult(paged.AsEnumerable());
        }

        public Task<IEnumerable<TodoItem>> GetAllAsync()
        {
            return Task.FromResult(_items.AsEnumerable());
        }

        // Copilot user suggestion change
        public Task<TodoItem> GetByIdAsync(string id)
        {
            var item = _items.FirstOrDefault(x => x.ID == id);
            return Task.FromResult(item);
        }

        // Copilot user suggestion change
        public Task InsertAsync(TodoItem item)
        {
            _items.Add(item);
            return Task.CompletedTask;
        }

        // Copilot user suggestion change
        public Task UpdateAsync(TodoItem item)
        {
            var index = _items.FindIndex(x => x.ID == item.ID);
            if (index >= 0)
                _items[index] = item;
            return Task.CompletedTask;
        }

        // Copilot user suggestion change
        public Task DeleteAsync(string id)
        {
            var item = _items.FirstOrDefault(x => x.ID == id);
            if (item != null)
                _items.Remove(item);
            return Task.CompletedTask;
        }

        // Copilot user suggestion change
        public Task<bool> DoesItemExistAsync(string id)
        {
            var exists = _items.Any(x => x.ID == id);
            return Task.FromResult(exists);
        }
    }
}
