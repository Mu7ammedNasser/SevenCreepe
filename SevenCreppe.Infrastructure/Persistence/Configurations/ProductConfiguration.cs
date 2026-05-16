using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SevenCreepe.Domain;

namespace SevenCreppe.Infrastructure
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable("Products");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Slug)
                   .IsRequired()
                   .HasMaxLength(250);

            builder.Property(x => x.NameEn)
                   .IsRequired()
                   .HasMaxLength(250);

            builder.Property(x => x.NameAr)
                   .IsRequired()
                   .HasMaxLength(250);

            builder.Property(x => x.DescriptionEn)
                   .HasMaxLength(4000);

            builder.Property(x => x.DescriptionAr)
                   .HasMaxLength(4000);

            builder.Property(x => x.BasePrice)
                   .IsRequired();

            builder.Property(x => x.IsActive)
                   .IsRequired();

            builder.Property(x => x.HasVariants)
                   .IsRequired();

            builder.Property(x => x.ImageUrl)
                   .HasMaxLength(500);

            // Product (many) -> Category (1)
            builder.HasOne(x => x.Category)
                   .WithMany(x => x.Products)
                   .HasForeignKey(x => x.CategoryId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Product (1) -> Variants (many)
            builder.HasMany(x => x.Variants)
                   .WithOne(x => x.Product)
                   .HasForeignKey(x => x.ProductId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(x => x.CategoryId);
        }
    }
}
