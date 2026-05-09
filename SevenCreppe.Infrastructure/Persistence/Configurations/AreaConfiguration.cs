using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SevenCreepe.Domain;

namespace SevenCreppe.Infrastructure.Persistence.Configurations
{
    public class AreaConfiguration : IEntityTypeConfiguration<Area>
    {
        public void Configure(EntityTypeBuilder<Area> builder)
        {
            builder.ToTable("Areas");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.ShippingPrice)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(x => x.IsActive)
                .IsRequired();

            builder.HasMany(x => x.Orders)
                .WithOne(o => o.Area)
                .HasForeignKey(o => o.AreaId)
                .OnDelete(DeleteBehavior.Restrict); // Don't cascade delete orders if an area is deleted

            builder.HasData(
                new Area { Id = 1, Name = "مترو سيتي", ShippingPrice = 10m, IsActive = true },
                new Area { Id = 2, Name = "شارع الانصاري والمستقبل", ShippingPrice = 15m, IsActive = true },
                new Area { Id = 3, Name = "شارع مكة", ShippingPrice = 25m, IsActive = true },
                new Area { Id = 4, Name = "تقسيم شمال سيناء", ShippingPrice = 25m, IsActive = true },
                new Area { Id = 5, Name = "الشطر السادس والشطر السابع والشطر التامن والشطرالعاشر", ShippingPrice = 30m, IsActive = true },
                new Area { Id = 6, Name = "المعراج العلوي", ShippingPrice = 30m, IsActive = true },
                new Area { Id = 7, Name = "المعراج السفلي", ShippingPrice = 35m, IsActive = true },
                new Area { Id = 8, Name = "بيتشو", ShippingPrice = 35m, IsActive = true },
                new Area { Id = 9, Name = "تيجان", ShippingPrice = 35m, IsActive = true },
                new Area { Id = 10, Name = "بفاريا", ShippingPrice = 40m, IsActive = true },
                new Area { Id = 11, Name = "تبارك", ShippingPrice = 40m, IsActive = true },
                new Area { Id = 12, Name = "نادي وادي دجله", ShippingPrice = 30m, IsActive = true },
                new Area { Id = 13, Name = "شارع الزهراء الرائيسي", ShippingPrice = 30m, IsActive = true },
                new Area { Id = 14, Name = "شارع الجزاير", ShippingPrice = 45m, IsActive = true },
                new Area { Id = 15, Name = "صقر", ShippingPrice = 45m, IsActive = true },
                new Area { Id = 16, Name = "دجله", ShippingPrice = 40m, IsActive = true },
                new Area { Id = 17, Name = "نيركو", ShippingPrice = 35m, IsActive = true },
                new Area { Id = 18, Name = "سكنات المعادي", ShippingPrice = 40m, IsActive = true },
                new Area { Id = 19, Name = "السعادة", ShippingPrice = 35m, IsActive = true },
                new Area { Id = 20, Name = "جراند سيتي", ShippingPrice = 35m, IsActive = true },
                new Area { Id = 21, Name = "اشجار دارنا", ShippingPrice = 35m, IsActive = true },
                new Area { Id = 22, Name = "شارع النصر", ShippingPrice = 40m, IsActive = true },
                new Area { Id = 23, Name = "الاسلكي", ShippingPrice = 40m, IsActive = true },
                new Area { Id = 24, Name = "امداد الامل", ShippingPrice = 35m, IsActive = true }
            );
        }
    }
}
