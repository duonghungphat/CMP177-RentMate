namespace Project.Core.Models
{
    public class Category : BaseEntity
    {
        public string CategoryName { get; set; } = string.Empty;

        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        public string? ImageUrl { get; set; }

        // Danh mục 2 cấp: null là danh mục cha, có giá trị là danh mục con
        public int? ParentCategoryId { get; set; }

        public Category? ParentCategory { get; set; }

        public ICollection<Category> Children { get; set; } = new List<Category>();

        public byte[] RowVersion { get; set; } = Array.Empty<byte>();

        public ICollection<Item> Items { get; set; } = new List<Item>();
    }
}
