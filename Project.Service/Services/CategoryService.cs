using Microsoft.EntityFrameworkCore;
using Project.Core.Interfaces.Persistence;
using Project.Service.DTOs.Categories;
using Project.Service.Interfaces;

namespace Project.Service.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CategoryService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // Chỉ trả danh mục đang hoạt động; mỗi danh mục cha đứng ngay trước các danh mục con của nó
        public async Task<List<CategoryDto>> GetAllAsync()
        {
            var categories = await _unitOfWork.Categories
                .BuildQuery(c => c.IsActive && (c.ParentCategory == null || c.ParentCategory.IsActive))
                .OrderBy(c => c.CategoryName)
                .Select(c => new CategoryDto
                {
                    CategoryId = c.Id,
                    CategoryName = c.CategoryName,
                    Description = c.Description,
                    IsActive = c.IsActive,
                    ImageUrl = c.ImageUrl,
                    ParentCategoryId = c.ParentCategoryId
                })
                .ToListAsync();

            var ordered = new List<CategoryDto>();
            foreach (var parent in categories.Where(c => c.ParentCategoryId == null))
            {
                ordered.Add(parent);
                ordered.AddRange(categories.Where(c => c.ParentCategoryId == parent.CategoryId));
            }

            return ordered;
        }

        public async Task<CategoryDto?> GetByIdAsync(int id)
        {
            return await _unitOfWork.Categories
                .BuildQuery(c => c.Id == id && c.IsActive)
                .Select(c => new CategoryDto
                {
                    CategoryId = c.Id,
                    CategoryName = c.CategoryName,
                    Description = c.Description,
                    IsActive = c.IsActive,
                    ImageUrl = c.ImageUrl,
                    ParentCategoryId = c.ParentCategoryId
                })
                .FirstOrDefaultAsync();
        }
    }
}
