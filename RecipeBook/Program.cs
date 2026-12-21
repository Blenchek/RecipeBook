using System.Globalization;
using System.Text.Json;
using RecipeBook.Models;
using RecipeBook.Services;
namespace RecipeBook;

internal class Program
{
    static async Task Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        string filePath = Path.Combine(AppContext.BaseDirectory,"recipes.json");
        JsonStorage storage = new JsonStorage(filePath);
        RecipeBookService service;
        try
        {
            service = await storage.LoadAsync();
            Console.WriteLine("Данные успешно загружены.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка загрузки: " + ex.Message);
            service = new RecipeBookService();
        }
        bool running = true;
        while (running)
        {
            Console.WriteLine();
            Console.WriteLine("==================================");
            Console.WriteLine("          RECIPE BOOK");
            Console.WriteLine("          КНИГА РЕЦЕПТОВ");
            Console.WriteLine("==================================");
            Console.WriteLine("1. Управление рецептами");
            Console.WriteLine("2. Управление ингредиентами");
            Console.WriteLine("3. Управление категориями");
            Console.WriteLine("4. Порции и список покупок");
            Console.WriteLine("5. Избранные рецепты");
            Console.WriteLine("6. Сохранить данные");
            Console.WriteLine("7. Загрузить данные");
            Console.WriteLine("0. Выход");
            Console.WriteLine("==================================");
            int choice = ReadInt("Выберите действие: ", 0, 7);
            switch (choice)
            {
                case 1:
                    RecipeMenu(service);
                    break;
                case 2:
                    IngredientMenu(service);
                    break;
                case 3:
                    CategoryMenu(service);
                    break;
                case 4:
                    PortionsMenu(service);
                    break;
                case 5:
                    FavoritesMenu(service);
                    break;
                case 6:
                    await SaveData(storage, service);
                    break;
                case 7:
                    try
                    {
                        service = await storage.LoadAsync();
                        Console.WriteLine("Данные успешно загружены.");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Ошибка загрузки: " + ex.Message);
                    }
                    break;
                case 0:
                    await SaveData(storage, service);
                    running = false;
                    Console.WriteLine("Программа завершена.");
                    break;
            }
        }
    }
    static int ReadInt(string message, int min, int max)
    {
        while (true)
        {
            Console.Write(message);
            string input = Console.ReadLine() ?? "";
            if (int.TryParse(input, out int result) &&
                result >= min && result <= max)
            {
                return result;
            }
            Console.WriteLine($"Введите целое число от {min} до {max}.");
        }
    }
    static decimal ReadDecimal(string message)
    {
        while (true)
        {
            Console.Write(message);
            string input = Console.ReadLine() ?? "";
            bool valid =
                decimal.TryParse(
                    input,
                    NumberStyles.Number,
                    CultureInfo.CurrentCulture,
                    out decimal result)
                ||
                decimal.TryParse(
                    input,
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out result);
            if (valid && result > 0)
                return result;
            Console.WriteLine("Введите положительное число.");
        }
    }
    static string ReadRequired(string message)
    {
        while (true)
        {
            Console.Write(message);
            string input = Console.ReadLine() ?? "";
            if (!string.IsNullOrWhiteSpace(input))
                return input.Trim();
            Console.WriteLine("Поле не может быть пустым.");
        }
    }
    static string ReadMultiline(string message)
    {
        Console.WriteLine(message);
        Console.WriteLine("Вводите текст. Пустая строка завершает ввод:");
        List<string> lines = new();
        while (true)
        {
            string line = Console.ReadLine() ?? "";
            if (string.IsNullOrWhiteSpace(line))
                break;
            lines.Add(line);
        }
        if (lines.Count == 0)
            return "Описание отсутствует.";
        return string.Join(Environment.NewLine, lines);
    }
    static void Pause()
    {
        Console.WriteLine();
        Console.WriteLine("Нажмите Enter для продолжения...");
        Console.ReadLine();
    }
    static async Task SaveData(JsonStorage storage, RecipeBookService service)
    {
        try
        {
            await storage.SaveAsync(service);
            Console.WriteLine("Данные успешно сохранены.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка сохранения: " + ex.Message);
        }
    }
    static Recipe? SelectRecipe(RecipeBookService service)
    {
        if (service.Recipes.Count == 0)
        {
            Console.WriteLine("Рецептов пока нет.");
            return null;
        }
        Console.WriteLine();
        for (int i = 0; i < service.Recipes.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {service.Recipes[i].Name}");
        }
        Console.WriteLine("0. Отмена");
        int choice = ReadInt("Выберите рецепт: ", 0,service.Recipes.Count);
        if (choice == 0)
            return null;
        return service.Recipes[choice - 1];
    }
    static void ShowRecipes(RecipeBookService service)
    {
        if (service.Recipes.Count == 0)
        {
            Console.WriteLine("Список рецептов пуст.");
            return;
        }
        foreach (Recipe recipe in service.Recipes)
        {
            Console.WriteLine();
            ShowRecipe(recipe, service);
        }
    }
    static void ShowRecipe(Recipe recipe, RecipeBookService service)
    {
        Console.WriteLine("----------------------------------");
        Console.WriteLine("Название: " + recipe.Name);
        Console.WriteLine("Порции: " + recipe.Servings);
        Console.WriteLine("Категория: " + service.GetCategoryName(recipe.CategoryId));
        Console.WriteLine("Избранное: " + (recipe.IsFavorite ? "Да" : "Нет"));
        Console.WriteLine("Описание:");
        Console.WriteLine(recipe.Instructions);
        Console.WriteLine("Ингредиенты:");
        if (recipe.Ingredients.Count == 0)
        {
            Console.WriteLine("Ингредиенты отсутствуют.");
        }
        else
        {
            foreach (Ingredient ingredient in recipe.Ingredients)
            {
                Console.WriteLine(
                    $"- {ingredient.Name}: " +
                    $"{ingredient.Quantity} {ingredient.Unit}");
            }
        }
        Console.WriteLine("----------------------------------");
    }
    static void ShowIngredients(Recipe recipe)
    {
        Console.WriteLine();
        Console.WriteLine("Ингредиенты рецепта: " + recipe.Name);
        if (recipe.Ingredients.Count == 0)
        {
            Console.WriteLine("Список ингредиентов пуст.");
            return;
        }
        for (int i = 0; i < recipe.Ingredients.Count; i++)
        {
            Ingredient ingredient = recipe.Ingredients[i];
            Console.WriteLine(
                $"{i + 1}. {ingredient.Name} — " +
                $"{ingredient.Quantity} {ingredient.Unit}");
        }
    }
    static void ShowCategories(RecipeBookService service)
    {
        if (service.Categories.Count == 0)
        {
            Console.WriteLine("Категорий пока нет.");
            return;
        }
        for (int i = 0; i < service.Categories.Count; i++)
        {
            Console.WriteLine(
                $"{i + 1}. {service.Categories[i].Name}");
        }
    }

    static void RecipeMenu(RecipeBookService service)
    {
        bool back = false;
        while (!back)
        {
            Console.WriteLine();
            Console.WriteLine("=== УПРАВЛЕНИЕ РЕЦЕПТАМИ ===");
            Console.WriteLine("1. Добавить рецепт");
            Console.WriteLine("2. Показать все рецепты");
            Console.WriteLine("3. Изменить описание");
            Console.WriteLine("4. Найти рецепт по названию");
            Console.WriteLine("5. Удалить рецепт");
            Console.WriteLine("0. Назад");
            int choice = ReadInt("Ваш выбор: ", 0, 5);
            switch (choice)
            {
                case 1:
                    {
                        string name = ReadRequired("Название рецепта: ");
                        string description = ReadMultiline("Описание приготовления:");
                        int servings = ReadInt("Количество порций: ", 1, 1000);
                        service.AddRecipe(name, description, servings);
                        Console.WriteLine("Рецепт успешно добавлен!");
                        break;
                    }
                case 2:
                    ShowRecipes(service);
                    break;
                case 3:
                    {
                        Recipe? recipe = SelectRecipe(service);
                        if (recipe == null)
                            break;
                        string description = ReadMultiline("Новое описание:");
                        service.UpdateDescription(
                            recipe.Id, description);
                        Console.WriteLine("Описание изменено.");
                        break;
                    }
                case 4:
                    {
                        string name = ReadRequired("Введите название для поиска: ");
                        var results =
                            service.SearchRecipesByName(name).ToList();
                        if (results.Count == 0)
                        {
                            Console.WriteLine("Рецепты не найдены.");
                        }
                        else
                        {
                            foreach (Recipe recipe in results)
                                ShowRecipe(recipe, service);
                        }
                        break;
                    }
                case 5:
                    {
                        Recipe? recipe = SelectRecipe(service);
                        if (recipe == null)
                            break;
                        service.DeleteRecipe(recipe.Id);
                        Console.WriteLine("Рецепт удалён.");
                        break;
                    }
                case 0:
                    back = true;
                    break;
            }
            if (!back)
                Pause();
        }
    }
    static void IngredientMenu(RecipeBookService service)
    {
        bool back = false;
        while (!back)
        {
            Console.WriteLine();
            Console.WriteLine("=== УПРАВЛЕНИЕ ИНГРЕДИЕНТАМИ ===");
            Console.WriteLine("1. Добавить ингредиент");
            Console.WriteLine("2. Изменить количество");
            Console.WriteLine("3. Удалить ингредиент");
            Console.WriteLine("4. Показать состав рецепта");
            Console.WriteLine("5. Найти рецепты по продукту");
            Console.WriteLine("0. Назад");
            int choice = ReadInt("Ваш выбор: ", 0, 5);
            switch (choice)
            {
                case 1:
                    {
                        Recipe? recipe = SelectRecipe(service);
                        if (recipe == null)
                            break;
                        string name = ReadRequired("Название продукта: ");
                        decimal quantity = ReadDecimal("Количество: ");
                        string unit = ReadRequired("Единица измерения (г, кг, мл, шт.): ");
                        Ingredient ingredient = new Ingredient
                        {
                            Name = name,
                            Quantity = quantity,
                            Unit = unit
                        };
                        service.AddIngredient(recipe.Id, ingredient);
                        Console.WriteLine("Ингредиент добавлен.");
                        break;
                    }
                case 2:
                    {
                        Recipe? recipe = SelectRecipe(service);
                        if (recipe == null)
                            break;
                        ShowIngredients(recipe);
                        if (recipe.Ingredients.Count == 0)
                            break;
                        int index = ReadInt("Номер ингредиента: ", 1, recipe.Ingredients.Count);
                        decimal quantity = ReadDecimal("Новое количество: ");
                        service.UpdateIngredientQuantity(
                            recipe.Id,
                            index - 1,
                            quantity);
                        Console.WriteLine("Количество изменено.");
                        break;
                    }
                case 3:
                    {
                        Recipe? recipe = SelectRecipe(service);
                        if (recipe == null)
                            break;
                        ShowIngredients(recipe);
                        if (recipe.Ingredients.Count == 0)
                            break;
                        int index = ReadInt("Номер ингредиента для удаления: ", 1, recipe.Ingredients.Count);
                        service.DeleteIngredient(
                            recipe.Id,
                            index - 1);
                        Console.WriteLine("Ингредиент удалён.");
                        break;
                    }
                case 4:
                    {
                        Recipe? recipe = SelectRecipe(service);
                        if (recipe != null)
                            ShowIngredients(recipe);
                        break;
                    }
                case 5:
                    {
                        string name = ReadRequired("Введите название продукта: ");
                        var results =
                            service.SearchRecipesByIngredient(name).ToList();
                        if (results.Count == 0)
                        {
                            Console.WriteLine("Рецепты с таким продуктом не найдены.");
                        }
                        else
                        {
                            Console.WriteLine("Найденные рецепты:");
                            foreach (Recipe recipe in results)
                                Console.WriteLine("- " + recipe.Name);
                        }
                        break;
                    }
                case 0:
                    back = true;
                    break;
            }
            if (!back)
                Pause();
        }
    }
    static void CategoryMenu(RecipeBookService service)
    {
        bool back = false;
        while (!back)
        {
            Console.WriteLine();
            Console.WriteLine("=== УПРАВЛЕНИЕ КАТЕГОРИЯМИ ===");
            Console.WriteLine("1. Создать категорию");
            Console.WriteLine("2. Назначить категорию рецепту");
            Console.WriteLine("3. Переименовать категорию");
            Console.WriteLine("4. Показать рецепты категории");
            Console.WriteLine("5. Удалить категорию");
            Console.WriteLine("0. Назад");
            int choice = ReadInt("Ваш выбор: ", 0, 5);
            switch (choice)
            {
                case 1:
                    {
                        string name = ReadRequired("Название категории: ");
                        bool exists = service.Categories.Any(c =>
                            string.Equals(
                                c.Name,
                                name,
                                StringComparison.OrdinalIgnoreCase));
                        if (exists)
                        {
                            Console.WriteLine("Такая категория уже существует.");
                            break;
                        }
                        service.CreateCategory(name);
                        Console.WriteLine("Категория создана.");
                        break;
                    }
                case 2:
                    {
                        Recipe? recipe = SelectRecipe(service);
                        if (recipe == null)
                            break;
                        if (service.Categories.Count == 0)
                        {
                            Console.WriteLine("Сначала создайте категорию.");
                            break;
                        }
                        ShowCategories(service);
                        Console.WriteLine("0. Без категории");
                        int index = ReadInt("Выберите категорию: ", 0, service.Categories.Count);
                        Guid? categoryId = index == 0
                            ? null
                            : service.Categories[index - 1].Id;
                        service.AssignCategory(recipe.Id, categoryId);
                        Console.WriteLine("Категория назначена.");
                        break;
                    }
                case 3:
                    {
                        if (service.Categories.Count == 0)
                        {
                            Console.WriteLine("Категорий нет.");
                            break;
                        }
                        ShowCategories(service);
                        int index = ReadInt("Выберите категорию: ", 1, service.Categories.Count);
                        string newName = ReadRequired("Новое название: ");
                        bool exists = service.Categories.Any(c =>
                            c.Id != service.Categories[index - 1].Id &&
                            string.Equals(
                                c.Name,
                                newName,
                                StringComparison.OrdinalIgnoreCase));
                        if (exists)
                        {
                            Console.WriteLine("Категория с таким названием уже существует.");
                            break;
                        }
                        service.RenameCategory(
                            service.Categories[index - 1].Id,
                            newName);
                        Console.WriteLine("Категория переименована.");
                        break;
                    }
                case 4:
                    {
                        if (service.Categories.Count == 0)
                        {
                            Console.WriteLine("Категорий нет.");
                            break;
                        }
                        ShowCategories(service);
                        int index = ReadInt("Выберите категорию: ", 1, service.Categories.Count);
                        Guid categoryId = service.Categories[index - 1].Id;
                        var recipes = service.GetRecipesByCategory(categoryId).ToList();
                        if (recipes.Count == 0)
                        {
                            Console.WriteLine("В этой категории нет рецептов.");
                        }
                        else
                        {
                            foreach (Recipe recipe in recipes)
                                Console.WriteLine("- " + recipe.Name);
                        }
                        break;
                    }
                case 5:
                    {
                        if (service.Categories.Count == 0)
                        {
                            Console.WriteLine("Категорий нет.");
                            break;
                        }
                        ShowCategories(service);
                        int index = ReadInt("Выберите категорию для удаления: ", 1, service.Categories.Count);
                        bool deleted = service.DeleteCategory(service.Categories[index - 1].Id);
                        if (deleted)
                        {
                            Console.WriteLine("Категория удалена.");
                        }
                        else
                        {
                            Console.WriteLine("Нельзя удалить категорию, " + "которая используется рецептами.");
                        }
                        break;
                    }
                case 0:
                    back = true;
                    break;
            }
            if (!back)
                Pause();
        }
    }
    static void PortionsMenu(RecipeBookService service)
    {
        bool back = false;
        while (!back)
        {
            Console.WriteLine();
            Console.WriteLine("=== ПОРЦИИ И ПОКУПКИ ===");
            Console.WriteLine("1. Пересчитать ингредиенты");
            Console.WriteLine("2. Создать список покупок из двух рецептов");
            Console.WriteLine("0. Назад");
            int choice = ReadInt("Ваш выбор: ", 0, 2);
            switch (choice)
            {
                case 1:
                    {
                        Recipe? recipe = SelectRecipe(service);
                        if (recipe == null)
                            break;
                        Console.WriteLine($"Исходное количество порций: {recipe.Servings}");
                        int newServings = ReadInt("Для скольких порций пересчитать? ", 1, 1000);
                        List<Ingredient> scaled = service.ScaleIngredients(recipe, newServings);
                        Console.WriteLine();
                        Console.WriteLine($"Ингредиенты для {newServings} порций:");
                        foreach (Ingredient ingredient in scaled)
                        {
                            Console.WriteLine(
                                $"- {ingredient.Name}: " +
                                $"{ingredient.Quantity:F2} {ingredient.Unit}");
                        }
                        break;
                    }
                case 2:
                    {
                        if (service.Recipes.Count < 2)
                        {
                            Console.WriteLine("Для списка покупок нужны два рецепта.");
                            break;
                        }
                        Console.WriteLine("Первый рецепт:");
                        Recipe? first = SelectRecipe(service);
                        if (first == null)
                            break;
                        Console.WriteLine("Второй рецепт:");
                        Recipe? second = SelectRecipe(service);
                        if (second == null)
                            break;
                        if (first.Id == second.Id)
                        {
                            Console.WriteLine("Выберите два разных рецепта.");
                            break;
                        }
                        List<Ingredient> shoppingList = service.BuildShoppingList(first, second);
                        Console.WriteLine();
                        Console.WriteLine("=== СПИСОК ПОКУПОК ===");
                        foreach (Ingredient ingredient in shoppingList)
                        {
                            Console.WriteLine(
                                $"- {ingredient.Name}: " +
                                $"{ingredient.Quantity} {ingredient.Unit}");
                        }
                        break;
                    }
                case 0:
                    back = true;
                    break;
            }
            if (!back)
                Pause();
        }
    }
    static void FavoritesMenu(RecipeBookService service)
    {
        bool back = false;
        while (!back)
        {
            Console.WriteLine();
            Console.WriteLine("=== ИЗБРАННЫЕ РЕЦЕПТЫ ===");
            Console.WriteLine("1. Добавить в избранное");
            Console.WriteLine("2. Удалить из избранного");
            Console.WriteLine("3. Показать избранные рецепты");
            Console.WriteLine("0. Назад");
            int choice = ReadInt("Ваш выбор: ", 0, 3);
            switch (choice)
            {
                case 1:
                    {
                        Recipe? recipe = SelectRecipe(service);
                        if (recipe == null)
                            break;
                        service.AddToFavorites(recipe.Id);
                        Console.WriteLine("Рецепт добавлен в избранное.");
                        break;
                    }
                case 2:
                    {
                        List<Recipe> favorites =
                            service.GetFavoriteRecipes().ToList();
                        if (favorites.Count == 0)
                        {
                            Console.WriteLine("Избранных рецептов пока нет.");
                            break;
                        }
                        for (int i = 0; i < favorites.Count; i++)
                        {
                            Console.WriteLine(
                                $"{i + 1}. {favorites[i].Name}");
                        }
                        int index = ReadInt("Выберите рецепт: ", 1, favorites.Count);
                        service.RemoveFromFavorites(
                        favorites[index - 1].Id);
                        Console.WriteLine("Рецепт удалён из избранного.");
                        break;
                    }
                case 3:
                    {
                        List<Recipe> favorites =
                            service.GetFavoriteRecipes().ToList();
                        if (favorites.Count == 0)
                        {
                            Console.WriteLine("Избранных рецептов пока нет.");
                        }
                        else
                        {
                            foreach (Recipe recipe in favorites)
                            {
                                ShowRecipe(recipe, service);
                            }
                        }
                        break;
                    }
                case 0:
                    back = true;
                    break;
            }
            if (!back)
                Pause();
        }
    }
}