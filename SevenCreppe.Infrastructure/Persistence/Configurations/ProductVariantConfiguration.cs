using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SevenCreepe.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SevenCreppe.Infrastructure
{
    public class ProductVariantConfiguration : IEntityTypeConfiguration<ProductVariant>
    {
        public void Configure(EntityTypeBuilder<ProductVariant> builder)
        {
            builder.ToTable("ProductVariants");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.NameEn)
                   .IsRequired()
                   .HasMaxLength(250);

            builder.Property(x => x.NameAr)
                   .IsRequired()
                   .HasMaxLength(250);

            builder.Property(x => x.DescriptionEn)
                   .HasMaxLength(2000);

            builder.Property(x => x.DescriptionAr)
                   .HasMaxLength(2000);

            builder.Property(x => x.Price)
                   .IsRequired();

            builder.Property(x => x.IsActive)
                   .IsRequired();

            builder.HasOne(x => x.Product)
                   .WithMany(x => x.Variants)
                   .HasForeignKey(x => x.ProductId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
