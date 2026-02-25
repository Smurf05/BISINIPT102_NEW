using System.Threading;
using System.Threading.Tasks;

namespace IPT102BisInRepository.Interfaces
{
    public interface IRepository
    {
        Task<IEnumerable<T>> GetAllAsync<T>(string storedProcedure, object parameters = null);
        Task<T> GetByIdAsync<T>(string storedProcedure, object parameters);
        Task<int> ExecuteAsync(string storedProcedure, object parameters);
    }
}