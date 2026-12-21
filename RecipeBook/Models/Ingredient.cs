using System;
using System.Collections.Generic;
using System.Text;

namespace RecipeBook.Models;

public class Ingredient
{
    public string Name { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string Unit { get; set; } = string.Empty;
}