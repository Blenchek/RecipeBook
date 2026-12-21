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
    public async Task<RecipeBookService> LoadAsync()
    {
        if (!File.Exists(filePath))
        {
            return new RecipeBookService();
        }
        string json = await File.ReadAllTextAsync(filePath);
        var data = JsonSerializer.Deserialize<StorageData>(
            json, options);
        if (data == null)
        {
            throw new JsonException("Файл содержит пустые данные.");
        }
        return new RecipeBookService(
            data.Recipes,
            data.Categories);
    }
    public class StorageData
    {
        public List<Recipe> Recipes { get; set; } = new();
        public List<Category> Categories { get; set; } = new();
    }
}