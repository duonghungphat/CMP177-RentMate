using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Project.Core.Enums;
using Project.Core.Interfaces.Persistence;
using Project.Core.Models;
using Project.Service.DTOs.Items;
using Project.Service.Interfaces;

namespace Project.Service.Services
{
    public class ItemService : IItemService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ItemService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        private static readonly Expression<Func<Item, bool>> IsPublic =
            i => i.Status == ItemStatus.Available || i.Status == ItemStatus.Rented;

        private static readonly Expression<Func<Item, ItemDto>> ToDto = i => new ItemDto
        {
            ItemId = i.Id,
            ItemName = i.ItemName,
            Brand = i.Brand,
            Description = i.Description,
            KnownDefects = i.KnownDefects,
            RequireVerifiedRenter = i.RequireVerifiedRenter,
            PricePerDay = i.PricePerDay,
            DepositAmount = i.DepositAmount,
            Condition = i.Condition.ToString(),
            Status = i.Status.ToString(),
            RejectionReason = i.RejectionReason,
            Province = i.Province,
            Area = i.Area,
            DiscountPercent = i.DiscountPercent,
            DiscountMinDays = i.DiscountMinDays,
            CategoryId = i.CategoryId,
            CategoryName = i.Category.CategoryName,
            OwnerId = i.OwnerId,
            OwnerName = i.Owner.FullName,
            OwnerAvatarUrl = i.Owner.AvatarUrl,
            RentCount = 0,
            CreatedAt = i.CreatedAt,
            ImageUrl = i.Images
                .OrderByDescending(img => img.IsPrimary).ThenBy(img => img.Id)
                .Select(img => img.ImageUrl)
                .FirstOrDefault(),
            Images = i.Images
                .OrderByDescending(img => img.IsPrimary).ThenBy(img => img.Id)
                .Select(img => new ItemImageDto
                {
                    ImageId = img.Id,
                    ImageUrl = img.ImageUrl,
                    IsPrimary = img.IsPrimary
                })
                .ToList()
        };

        public async Task<List<ItemDto>> GetAllAsync(int? categoryId = null, string? search = null, string? province = null)
        {
            var query = _unitOfWork.Items.BuildQuery(IsPublic);

            if (categoryId.HasValue)
            {
                int id = categoryId.Value;
                query = query.Where(i => i.CategoryId == id || i.Category.ParentCategoryId == id);
            }

            if (!string.IsNullOrWhiteSpace(province))
            {
                string prov = province.Trim();
                query = query.Where(i => i.Province == prov);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                string keyword = search.Trim();
                query = query.Where(i =>
                    i.ItemName.Contains(keyword) ||
                    (i.Brand != null && i.Brand.Contains(keyword)) ||
                    (i.Description != null && i.Description.Contains(keyword)) ||
                    i.Category.CategoryName.Contains(keyword));
            }

            return await query
                .OrderByDescending(i => i.CreatedAt)
                .Select(ToDto)
                .ToListAsync();
        }

        public async Task<ItemDto?> GetByIdAsync(int id)
        {
            return await _unitOfWork.Items
                .BuildQuery(IsPublic)
                .Where(i => i.Id == id)
                .Select(ToDto)
                .FirstOrDefaultAsync();
        }
    }
}
