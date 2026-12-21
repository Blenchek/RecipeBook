using RecipeBook.Models;

namespace RecipeBook.Services;

public class RecipeBookService
{
    public List<Recipe> Recipes { get; private set; }

    public List<Category> Categories { get; private set; }

    public RecipeBookService(
        List<Recipe>? recipes = null,
        List<Category>? categories = null)
    {
        Recipes = recipes ?? new List<Recipe>();
        Categories = categories ?? new List<Category>();
    }
    public Recipe AddRecipe(string name, string instructions, int servings)
    {
        Recipe recipe = new Recipe
        {
            Name = name,
            Instructions = instructions,
            Servings = servings
        };

        Recipes.Add(recipe);

        return recipe;
    }

    public bool UpdateDescription(Guid id, string newDescription)
    {
        Recipe? recipe = Recipes.FirstOrDefault(r => r.Id == id);

        if (recipe == null)
            return false;

        recipe.Instructions = newDescription;

        return true;
    }
    public IEnumerable<Recipe> SearchRecipesByName(string name)
    {
        string search = name.Trim();

        return Recipes.Where(r =>
            r.Name.Contains(search, StringComparison.OrdinalIgnoreCase));
    }

    public bool DeleteRecipe(Guid id)
    {
        Recipe? recipe = Recipes.FirstOrDefault(r => r.Id == id);

        if (recipe == null)
            return false;

        Recipes.Remove(recipe);

        return true;
    }
    public bool AddIngredient(Guid recipeId, Ingredient ingredient)
    {
        Recipe? recipe = Recipes.FirstOrDefault(r => r.Id == recipeId);

        if (recipe == null)
            return false;

        recipe.Ingredients.Add(ingredient);

        return true;
    }

    public bool UpdateIngredientQuantity(
        Guid recipeId,
        int ingredientIndex,
        decimal newQuantity)
    {
        Recipe? recipe = Recipes.FirstOrDefault(r => r.Id == recipeId);

        if (recipe == null ||
            ingredientIndex < 0 ||
            ingredientIndex >= recipe.Ingredients.Count)
            return false;

        recipe.Ingredients[ingredientIndex].Quantity = newQuantity;

        return true;
    }

    public bool DeleteIngredient(Guid recipeId, int ingredientIndex)
    {
        Recipe? recipe = Recipes.FirstOrDefault(r => r.Id == recipeId);

        if (recipe == null ||
            ingredientIndex < 0 ||
            ingredientIndex >= recipe.Ingredients.Count)
            return false;

        recipe.Ingredients.RemoveAt(ingredientIndex);

        return true;
    }

    public IEnumerable<Recipe> SearchRecipesByIngredient(string name)
    {
        return Recipes.Where(r =>
            r.Ingredients.Any(i =>
                i.Name.Contains(name, StringComparison.OrdinalIgnoreCase)));
    }

    public Category CreateCategory(string name)
    {
        Category category = new Category
        {
            Name = name
        };

        Categories.Add(category);

        return category;
    }

    public bool AssignCategory(Guid recipeId, Guid? categoryId)
    {
        Recipe? recipe = Recipes.FirstOrDefault(r => r.Id == recipeId);

        if (recipe == null)
            return false;

        if (categoryId.HasValue &&
            !Categories.Any(c => c.Id == categoryId.Value))
            return false;

        recipe.CategoryId = categoryId;

        return true;
    }

    public bool RenameCategory(Guid categoryId, string newName)
    {
        Category? category = Categories.FirstOrDefault(
            c => c.Id == categoryId);

        if (category == null)
            return false;

        category.Name = newName;

        return true;
    }

    public IEnumerable<Recipe> GetRecipesByCategory(Guid categoryId)
    {
        return Recipes.Where(r => r.CategoryId == categoryId);
    }

    public bool DeleteCategory(Guid categoryId)
    {
        Category? category = Categories.FirstOrDefault(
            c => c.Id == categoryId);

        if (category == null)
            return false;


        bool isUsed = Recipes.Any(r => r.CategoryId == categoryId);

        if (isUsed)
            return false;

        Categories.Remove(category);

        return true;
    }

    public string GetCategoryName(Guid? categoryId)
    {
        if (!categoryId.HasValue)
            return "Без категории";

        Category? category = Categories.FirstOrDefault(
            c => c.Id == categoryId.Value);

        return category?.Name ?? "Без категории";
    }

    public List<Ingredient> ScaleIngredients(
        Recipe recipe,
        int newServings)
    {
        if (newServings <= 0)
            throw new ArgumentException(
                "Количество порций должно быть больше нуля.");

        decimal multiplier = (decimal)newServings / recipe.Servings;

        List<Ingredient> result = new List<Ingredient>();

        foreach (Ingredient ingredient in recipe.Ingredients)
        {
            result.Add(new Ingredient
            {
                Name = ingredient.Name,
                Quantity = ingredient.Quantity * multiplier,
                Unit = ingredient.Unit
            });
        }

        return result;
    }

    public List<Ingredient> BuildShoppingList(
        Recipe firstRecipe,
        Recipe secondRecipe)
    {
        List<Ingredient> allIngredients = new List<Ingredient>();

        allIngredients.AddRange(firstRecipe.Ingredients);
        allIngredients.AddRange(secondRecipe.Ingredients);

        return allIngredients
            .GroupBy(i => new
            {
                Name = i.Name.Trim().ToUpperInvariant(),
                Unit = i.Unit.Trim().ToUpperInvariant()
            })
            .Select(group => new Ingredient
            {
                Name = group.First().Name,
                Unit = group.First().Unit,
                Quantity = group.Sum(i => i.Quantity)
            })
            .ToList();
    }

    public bool AddToFavorites(Guid recipeId)
    {
        Recipe? recipe = Recipes.FirstOrDefault(r => r.Id == recipeId);

        if (recipe == null)
            return false;

        recipe.IsFavorite = true;

        return true;
    }

    public bool RemoveFromFavorites(Guid recipeId)
    {
        Recipe? recipe = Recipes.FirstOrDefault(r => r.Id == recipeId);

        if (recipe == null)
            return false;

        recipe.IsFavorite = false;

        return true;
    }

    public IEnumerable<Recipe> GetFavoriteRecipes()
    {
        return Recipes.Where(r => r.IsFavorite);
    }
}