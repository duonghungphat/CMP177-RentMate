using Project.Service.DTOs.Items;

namespace Project.Service.Interfaces
{
    public interface IItemService
    {
        Task<List<ItemDto>> GetAllAsync(int? categoryId = null, string? search = null, string? province = null);
        Task<ItemDto?> GetByIdAsync(int id);
    }
}
