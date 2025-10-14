using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Entities
{

    public enum IngredientType
    {
        Basic,
        Fruit
    }

    public class Ingredient : BaseEntity
    {
        public required IngredientType Type { get; set; }

        public required string Name { get; set; }

        public Item Item { get; set; }
    }
}
