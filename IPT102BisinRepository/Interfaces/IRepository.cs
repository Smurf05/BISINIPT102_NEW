using System.Threading;
using System.Threading.Tasks;

namespace IPT102BisinRepository.Interfaces
{
    public interface IRepository<T>
    {
        Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<int> CreateAsync(T entity, CancellationToken cancellationToken = default);
        Task<bool> UpdateAsync(T entity, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
