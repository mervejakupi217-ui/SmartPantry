using System;
using System.Collections.Generic;
using System.Text;

namespace SmartPantry.Models
{
    public class RecipeIngredient
    {
        public string Name { get; set; } = "";
        public double Quantity { get; set; }
        public string Unit { get; set; } = "pcs";

    }
}
