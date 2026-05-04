using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SevenCreepe.Domain;

namespace SevenCreppe.Infrastructure
{
    public class CartItemExtraConfiguration : IEntityTypeConfiguration<CartItemExtra>
    {
        public void Configure(EntityTypeBuilder<CartItemExtra> builder)
        {
            builder.ToTable("CartItemExtras");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Quantity)
                   .IsRequired();

            builder.Property(x => x.UnitPrice)
                   .HasColumnType("decimal(18,2)")
                   .IsRequired();

            builder.HasOne(x => x.CartItem)
                   .WithMany(x => x.Extras)
                   .HasForeignKey(x => x.CartItemId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Extra)
                   .WithMany(x => x.CartItemExtras)
                   .HasForeignKey(x => x.ExtraId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
