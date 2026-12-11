using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Project.Core.Models;

namespace Project.Data.Configurations.Catalog
{
    public class ItemConfiguration : IEntityTypeConfiguration<Item>
    {
        public void Configure(EntityTypeBuilder<Item> builder)
        {
            builder.Property(i => i.Id).HasColumnName("ItemId");
            builder.Property(i => i.ItemName).HasMaxLength(200).IsRequired();
            builder.Property(i => i.Brand).HasMaxLength(60);
            builder.Property(i => i.KnownDefects).HasMaxLength(1000);

            builder.Property(i => i.PricePerDay).HasPrecision(18, 2);
            builder.Property(i => i.DepositAmount).HasPrecision(18, 2);

            builder.Property(i => i.RejectionReason).HasMaxLength(500);

            builder.Property(i => i.Province).HasMaxLength(50);
            builder.Property(i => i.Area).HasMaxLength(100);

            builder.HasIndex(i => i.Province);

            builder.HasOne(i => i.Owner)
                .WithMany(u => u.Items)
                .HasForeignKey(i => i.OwnerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(i => i.Category)
                .WithMany(c => c.Items)
                .HasForeignKey(i => i.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
