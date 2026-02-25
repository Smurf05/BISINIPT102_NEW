using IPT102BisInDomain.Models;

namespace IPT102BisInDomain.Commands
{
    public interface ICreateResident
    {
        Task<int> CreateAsync(ResidentModel resident);
    }
}