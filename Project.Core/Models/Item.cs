using Project.Core.Enums;

namespace Project.Core.Models
{
    public class Item : BaseEntity
    {
        public string ItemName { get; set; } = string.Empty;

        public string? Brand { get; set; }

        public string? Description { get; set; }

        public string? KnownDefects { get; set; }

        public bool RequireVerifiedRenter { get; set; }

        public decimal PricePerDay { get; set; }

        public decimal DepositAmount { get; set; }

        public ItemCondition Condition { get; set; } = ItemCondition.LikeNew;

        public ItemStatus Status { get; set; } = ItemStatus.PendingApproval;

        public string? RejectionReason { get; set; }

        public string? Province { get; set; }

        public string? Area { get; set; }

        public int DiscountPercent { get; set; }

        public int DiscountMinDays { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Foreign Keys
        public string OwnerId { get; set; } = string.Empty;

        public int CategoryId { get; set; }

        // Navigation
        public ApplicationUser Owner { get; set; } = null!;

        public Category Category { get; set; } = null!;

        public ICollection<ItemImage> Images { get; set; } = new List<ItemImage>();
    }
}
