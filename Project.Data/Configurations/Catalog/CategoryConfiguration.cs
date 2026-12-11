using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Project.Core.Models;

namespace Project.Data.Configurations.Catalog
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.Property(c => c.Id).HasColumnName("CategoryId");
            builder.Property(c => c.CategoryName).HasMaxLength(150).IsRequired();
            builder.Property(c => c.Description).HasMaxLength(500);
            builder.Property(c => c.RowVersion).IsRowVersion();
            builder.Property(c => c.ImageUrl).HasMaxLength(500);

            builder.HasOne(c => c.ParentCategory)
                .WithMany(c => c.Children)
                .HasForeignKey(c => c.ParentCategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
