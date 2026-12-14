using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class IngredientConfiguration : IEntityTypeConfiguration<Ingredient>
{
    public void Configure(EntityTypeBuilder<Ingredient> builder)
    {
        builder.ToTable("ingredients");

        builder.Property(c => c.Id)
            .HasColumnName("id");

        builder.Property(c => c.ArticleNumber)
            .HasColumnName("articlenumber")
            .HasMaxLength(15)
            .IsUnicode(false)
            .IsRequired();

        builder.HasIndex(c => c.ArticleNumber).IsUnique();

        builder.Property(c => c.Name)
            .HasColumnName("ingredientname")
            .HasMaxLength(80)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(c => c.PricePerKg)
            .HasColumnName("priceperkg")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(c => c.SupplierId).HasColumnName("supplier_id");

        builder.ToTable(c => c.HasCheckConstraint(
            "CK_Ingredient_PricePerKg_NonNegative",
            "priceperkg >= 0"
        ));
    }
}
