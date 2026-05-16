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

            builder.Property(x => x.NameAr)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.NameEn)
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
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasData(
                new Area { Id = 1, NameAr = "مترو سيتي", NameEn = "Metro City", ShippingPrice = 10m, IsActive = true },
                new Area { Id = 2, NameAr = "شارع الانصاري والمستقبل", NameEn = "Al-Ansari and Al-Mustaqbal St.", ShippingPrice = 15m, IsActive = true },
                new Area { Id = 3, NameAr = "شارع مكة", NameEn = "Mecca St.", ShippingPrice = 25m, IsActive = true },
                new Area { Id = 4, NameAr = "تقسيم شمال سيناء", NameEn = "North Sinai Division", ShippingPrice = 25m, IsActive = true },
                new Area { Id = 5, NameAr = "الشطر السادس والشطر السابع والشطر التامن والشطرالعاشر", NameEn = "Sector 6, 7, 8 and 10", ShippingPrice = 30m, IsActive = true },
                new Area { Id = 6, NameAr = "المعراج العلوي", NameEn = "Upper Maaraj", ShippingPrice = 30m, IsActive = true },
                new Area { Id = 7, NameAr = "المعراج السفلي", NameEn = "Lower Maaraj", ShippingPrice = 35m, IsActive = true },
                new Area { Id = 8, NameAr = "بيتشو", NameEn = "Beacho", ShippingPrice = 35m, IsActive = true },
                new Area { Id = 9, NameAr = "تيجان", NameEn = "Tijan", ShippingPrice = 35m, IsActive = true },
                new Area { Id = 10, NameAr = "بفاريا", NameEn = "Bavaria", ShippingPrice = 40m, IsActive = true },
                new Area { Id = 11, NameAr = "تبارك", NameEn = "Tabarak", ShippingPrice = 40m, IsActive = true },
                new Area { Id = 12, NameAr = "نادي وادي دجله", NameEn = "Wadi Degla Club", ShippingPrice = 30m, IsActive = true },
                new Area { Id = 13, NameAr = "شارع الزهراء الرائيسي", NameEn = "Zahraa Main St.", ShippingPrice = 30m, IsActive = true },
                new Area { Id = 14, NameAr = "شارع الجزاير", NameEn = "Algeria St.", ShippingPrice = 45m, IsActive = true },
                new Area { Id = 15, NameAr = "صقر", NameEn = "Sakr", ShippingPrice = 45m, IsActive = true },
                new Area { Id = 16, NameAr = "دجله", NameEn = "Degla", ShippingPrice = 40m, IsActive = true },
                new Area { Id = 17, NameAr = "نيركو", NameEn = "Nerco", ShippingPrice = 35m, IsActive = true },
                new Area { Id = 18, NameAr = "سكنات المعادي", NameEn = "Maadi Housing", ShippingPrice = 40m, IsActive = true },
                new Area { Id = 19, NameAr = "السعادة", NameEn = "El Saada", ShippingPrice = 35m, IsActive = true },
                new Area { Id = 20, NameAr = "جراند سيتي", NameEn = "Grand City", ShippingPrice = 35m, IsActive = true },
                new Area { Id = 21, NameAr = "اشجار دارنا", NameEn = "Ashgar Darna", ShippingPrice = 35m, IsActive = true },
                new Area { Id = 22, NameAr = "شارع النصر", NameEn = "El Nasr St.", ShippingPrice = 40m, IsActive = true },
                new Area { Id = 23, NameAr = "الاسلكي", NameEn = "Laselky", ShippingPrice = 40m, IsActive = true },
                new Area { Id = 24, NameAr = "امداد الامل", NameEn = "Emdad Al-Amal", ShippingPrice = 35m, IsActive = true }
            );
        }
    }
}
