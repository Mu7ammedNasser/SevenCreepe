using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SevenCreepe.Domain;

namespace SevenCreppe.Infrastructure
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.ToTable("Categories");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.NameEn)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(x => x.NameAr)
                       .IsRequired()
                       .HasMaxLength(200);

            builder.Property(x => x.DescriptionEn)
                       .HasMaxLength(2000);

            builder.Property(x => x.DescriptionAr)
                       .HasMaxLength(2000);

            builder.Property(x => x.IsActive)
                       .IsRequired();

            builder.Property(x => x.ImageUrl)
                   .HasMaxLength(500);

            builder.HasMany(x => x.Products)
                       .WithOne(x => x.Category)
                       .HasForeignKey(x => x.CategoryId);

        }
    }
}