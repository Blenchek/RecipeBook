using System;
using System.Collections.Generic;
using System.Text;

namespace RecipeBook.Models;

public class Recipe
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Instructions { get; set; } = string.Empty;
    public int Servings { get; set; } = 1;
    public List<Ingredient> Ingredients { get; set; } = new();
    public Guid? CategoryId { get; set; }
    public bool IsFavorite { get; set; } = false;
}