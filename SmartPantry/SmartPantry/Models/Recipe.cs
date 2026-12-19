using System;
using System.Collections.Generic;
using System.Text;

namespace SmartPantry.Models;

public class Recipe
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public string Instructions { get; set; } = "";
    public List<RecipeIngredient> Ingredients { get; set; } = new();



}
