using System.Text.Encodings.Web;
using System.Text.Json;
using TodoApi.Models;

namespace TodoApi.Services
{
    public class JsonTodoItemRepository : IRepository<TodoItem>
    {
        private readonly string _filePath;
        private readonly JsonSerializerOptions _jsonOptions;
        private readonly ILogger<JsonTodoItemRepository> _logger;

        public JsonTodoItemRepository(ILogger<JsonTodoItemRepository> logger, IConfiguration configuration)
        {
            _logger = logger;

            _filePath = configuration["UserStorage:JsonFilePath"] ?? "Data/todoItems.json";
            _jsonOptions = new JsonSerializerOptions
            {
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true
            };
        }

        public async Task AddAsync(TodoItem todoItem)
        {
            var todoItems = await LoadAllTodoItemsAsync();

            if (todoItem.Id == 0)
                todoItem.Id = todoItems.Count + 1;

            while (todoItems.Any(t => t.Id == todoItem.Id))
                todoItem.Id++;

            todoItems.Add(todoItem);
            await SaveAllTodoItemsAsync(todoItems);
        }

        public async Task<bool> AnyAsync(Func<TodoItem, bool> predicate)
        {
            var todoItems = await LoadAllTodoItemsAsync();
            return todoItems.Any(predicate);
        }

        public async Task DeleteAsync(int id)
        {
            var todoItems = await LoadAllTodoItemsAsync();
            var todoItem = todoItems.Find(t => t.Id == id);
            if (todoItem != null)
            {
                todoItems.Remove(todoItem);
                await SaveAllTodoItemsAsync(todoItems);
            }
        }

        public async Task<IEnumerable<TodoItem>> GetAllAsync()
        {
            return await LoadAllTodoItemsAsync();
        }

        public async Task<TodoItem?> GetByIdAsync(int id)
        {
            var todoItems = await LoadAllTodoItemsAsync();
            return todoItems.FirstOrDefault(t => t.Id == id);
        }

        public async Task UpdateAsync(TodoItem updatedTodoItem)
        {
            var todoItems = await LoadAllTodoItemsAsync();
            var todoItem = todoItems.Find(t => t.Id == updatedTodoItem.Id);
            if (todoItem != null)
            {
                todoItem.Name = updatedTodoItem.Name;
                todoItem.CreatedAt = updatedTodoItem.CreatedAt;
                todoItem.IsComplete = updatedTodoItem.IsComplete;
                await SaveAllTodoItemsAsync(todoItems);
            }
            else
                throw new KeyNotFoundException($"TodoItem with ID {updatedTodoItem.Id} not found.");
        }

        private async Task<List<TodoItem>> LoadAllTodoItemsAsync()
        {
            if (!File.Exists(_filePath))
                return new List<TodoItem>();

            using var stream = File.OpenRead(_filePath);
            return await JsonSerializer.DeserializeAsync<List<TodoItem>>(stream, _jsonOptions) ?? new List<TodoItem>();
        }

        private async Task SaveAllTodoItemsAsync(List<TodoItem> todoItems)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_filePath) ?? string.Empty);
                using var stream = File.Create(_filePath);
                await JsonSerializer.SerializeAsync(stream, todoItems, _jsonOptions);
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogError(ex, "Error saving todo items to file. Check file permissions.");
                throw;
            }
            catch (IOException ex)
            {
                _logger.LogError(ex, "Error saving todo items to file.");
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error while saving todo items.");
                throw;
            }
        }
    }
}