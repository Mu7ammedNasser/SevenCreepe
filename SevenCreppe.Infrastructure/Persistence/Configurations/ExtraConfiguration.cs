using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SevenCreepe.Domain;

namespace SevenCreppe.Infrastructure
{
    public class ExtraConfiguration : IEntityTypeConfiguration<Extra>
    {
        public void Configure(EntityTypeBuilder<Extra> builder)
        {
            builder.ToTable("Extras");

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

            builder.HasIndex(x => x.NameEn);
            builder.HasIndex(x => x.NameAr);
        }
    }
}
