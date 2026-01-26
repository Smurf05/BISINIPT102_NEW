using System;
using System.Threading;
using System.Threading.Tasks;

namespace IPT102BisinDomain.Commands
{
    public interface ICreateResident
    {
        Task<int> CreateAsync(
            string residentCode,
            string firstName,
            string lastName,
            string? middleName,
            string gender,
            DateOnly dateOfBirth,
            string civilStatus,
            CancellationToken cancellationToken = default);
    }
}
