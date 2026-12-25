using Core.Entities;

namespace Core.Interfaces;

public interface IIngredientRepository
{
    Task<IReadOnlyList<Ingredient>> ListAllAsync();
    Task<Ingredient?> FindByIdAsync(int id);
}
