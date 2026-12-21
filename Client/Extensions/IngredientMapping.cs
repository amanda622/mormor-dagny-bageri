using Client.DTOs;
using Core.Entities;

namespace Client.Extensions;

public static class IngredientMapping
{
    public static IngredientListDto MapTo(this Ingredient ingredient)
    {
        return new IngredientListDto
        {
            Id = ingredient.Id,
            ArticleNumber = ingredient.ArticleNumber,
            Name = ingredient.Name,
            PricePerKg = ingredient.PricePerKg,
            Supplier = ingredient.Supplier is null ? "Saknas" : ingredient.Supplier.Name
        };
    }
}