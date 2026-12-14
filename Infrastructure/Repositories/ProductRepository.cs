using Core.Entities;
using Core.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ProductRepository(RunStoreDbContext context) : IProductRepository
{
    public async Task<Ingredient?> FindByIdAsync(int id)
    {
        return await context.Products.FindAsync(id);
    }

    public Task<IReadOnlyList<Ingredient>> FindByNameAsync(string searchValue)
    {
        throw new NotImplementedException();
    }

    public async Task<IReadOnlyList<Ingredient>> ListAllAsync()
    {
        return await context.Products.ToListAsync();
    }
}
