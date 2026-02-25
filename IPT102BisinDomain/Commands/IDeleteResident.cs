using System.Threading;
using System.Threading.Tasks;

namespace IPT102BisInDomain.Commands
{
    public interface IDeleteResident
    {
        Task DeleteAsync(int id);
    }
}