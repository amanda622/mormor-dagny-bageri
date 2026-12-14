namespace Core.Entities;

public class Supplier : BaseEntity
{
    public required string Name { get; set; }
    public required string ContactPerson { get; set; }
    public required string Email { get; set; }
    public required string Phone { get; set; }
    public List<Ingredient> Ingredients { get; set; } = [];
    public List<Address> Addresses { get; set; } = [];
}
