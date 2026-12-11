using System.Data;
using Project.Core.Models;

namespace Project.Core.Interfaces.Persistence
{
    public interface IUnitOfWork
    {
        IRepository<Category> Categories { get; }
        IRepository<Item> Items { get; }
        IRepository<ItemImage> ItemImages { get; }

        Task<int> SaveChangesAsync();
        Task BeginTransactionAsync(IsolationLevel isolationLevel = IsolationLevel.ReadCommitted);
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    }
}