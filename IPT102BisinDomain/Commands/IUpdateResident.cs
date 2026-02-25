using IPT102BisInDomain.Models;

namespace IPT102BisInDomain.Commands
{
    public interface IUpdateResident
    {
        Task UpdateAsync(ResidentModel resident);
    }
}