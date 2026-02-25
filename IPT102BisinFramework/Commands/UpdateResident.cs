using System.Data;
using Dapper;
using IPT102BisInDomain.Commands;
using IPT102BisInDomain.Models;
using IPT102BisInRepository.Interfaces;

namespace IPT102BisInFramework.Commands
{
    public class UpdateResident : IUpdateResident
    {
        private readonly IRepository _repository;

        public UpdateResident(IRepository repository)
        {
            _repository = repository;
        }

        public async Task UpdateAsync(ResidentModel resident)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Rid", resident.Rid);
            parameters.Add("@Code", resident.Code);
            parameters.Add("@FirstName", resident.FirstName);
            parameters.Add("@LastName", resident.LastName);
            parameters.Add("@MiddleName", resident.MiddleName);
            parameters.Add("@Gender", resident.Gender);
            parameters.Add("@DateOfBirth", resident.DateOfBirth, DbType.Date);
            parameters.Add("@CivilStatus", resident.CivilStatus);

            await _repository.ExecuteAsync("UpdateResident", parameters);
        }
    }
}