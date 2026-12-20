namespace Client.DTOs;

public class IngredientListDto
{
    public int Id { get; set; }
    public required string ArticleNumber { get; set; }
    public required string Name { get; set; }
    public decimal PricePerKg { get; set; }
    public required string Supplier { get; set; }
}