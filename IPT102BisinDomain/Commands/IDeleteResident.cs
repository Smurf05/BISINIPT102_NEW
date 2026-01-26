using System.Threading;
using System.Threading.Tasks;

namespace IPT102BisinDomain.Commands
{
    public interface IDeleteResident
    {
        Task<bool> DeleteAsync(int residentId, CancellationToken cancellationToken = default);
    }
}
