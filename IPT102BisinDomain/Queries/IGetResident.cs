using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using IPT102BisinDomain.Models;

namespace IPT102BisinDomain.Queries
{
    public interface IGetResident
    {
        Task<ResidentModel?> GetByIdAsync(int residentId, CancellationToken cancellationToken = default);
        Task<ResidentModel?> GetByCodeAsync(string residentCode, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<ResidentModel>> GetAllAsync(CancellationToken cancellationToken = default);
    }
}
