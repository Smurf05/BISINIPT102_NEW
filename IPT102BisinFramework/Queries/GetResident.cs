using Dapper;
using IPT102BisInDomain.Models;
using IPT102BisInDomain.Queries;
using IPT102BisInRepository.Interfaces;

namespace IPT102BisInFramework.Queries
{
    public class GetResident : IGetResident
    {
        private readonly IRepository _repository;

        public GetResident(IRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<ResidentModel>> GetAllAsync()
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Rid", null, System.Data.DbType.Int32);
            return await _repository.GetAllAsync<ResidentModel>("GetResident", parameters);
        }

        public async Task<ResidentModel> GetByIdAsync(int id)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Rid", id, System.Data.DbType.Int32);
            return await _repository.GetByIdAsync<ResidentModel>("GetResident", parameters);
        }
    }
}