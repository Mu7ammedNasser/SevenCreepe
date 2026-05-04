using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SevenCreepe.Domain;

namespace SevenCreppe.Infrastructure
{
    public class OrderItemExtraConfiguration : IEntityTypeConfiguration<OrderItemExtra>
    {
        public void Configure(EntityTypeBuilder<OrderItemExtra> builder)
        {
            builder.ToTable("OrderItemExtras");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Quantity)
                   .IsRequired();

            builder.Property(x => x.UnitPrice)
                   .HasColumnType("decimal(18,2)")
                   .IsRequired();

            builder.HasOne(x => x.OrderItem)
                   .WithMany(x => x.Extras)
                   .HasForeignKey(x => x.OrderItemId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Extra)
                   .WithMany(x => x.OrderItemExtras)
                   .HasForeignKey(x => x.ExtraId)
                   .OnDelete(DeleteBehavior.Restrict);


        }
    }
}
