using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using IPT102BisInDomain.Models;

namespace IPT102BisInDomain.Queries
{
    public interface IGetResident
    {
        Task<IEnumerable<ResidentModel>> GetAllAsync();
        Task<ResidentModel> GetByIdAsync(int id);
    }
}