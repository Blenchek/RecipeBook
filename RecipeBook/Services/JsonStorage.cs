using System.Text.Json;
using RecipeBook.Models;
namespace RecipeBook.Services;

public class JsonStorage
{
    private readonly string filePath;
    private readonly JsonSerializerOptions options = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };
    public JsonStorage(string filePath)
    {
        this.filePath = filePath;
    }
    public async Task SaveAsync(RecipeBookService service)
    {
        var data = new
        {
            Recipes = service.Recipes,
            Categories = service.Categories
        };
        string json = JsonSerializer.Serialize(data, options);
        await File.WriteAllTextAsync(filePath, json);
    }
    // новая ветка
    public async Task<RecipeBookService> LoadAsync()
    {
        // Если фала нет создаётся пустая книга
        if (!File.Exists(filePath))
        {
            return new RecipeBookService();
        }

        // Здесь происходит чтение 
        string json = await File.ReadAllTextAsync(filePath);

        // провека данных в файле
        if (string.IsNullOrWhiteSpace(json))
        {
            return new RecipeBookService();
        }

        // преобразовывание json
        var data = JsonSerializer.Deserialize<StorageData>(
            json, options);

        // проверка отсутствия данных
        if (data == null)
        {
            return new RecipeBookService();
        }

        // востановки книги рецептов 
        return new RecipeBookService(
            data.Recipes ?? new List<Recipe>(),
            data.Categories ?? new List<Category>());
    }
    public class StorageData
    {
        public List<Recipe> Recipes { get; set; } = new();
        public List<Category> Categories { get; set; } = new();
    }
}