using Core.Entities;

namespace Core.Interfaces;

public interface IProductRepository
{
    Task<IReadOnlyList<Ingredient>> ListAllAsync();
    Task<Ingredient?> FindByIdAsync(int id);
    Task<IReadOnlyList<Ingredient>> FindByNameAsync(string searchValue);
}
