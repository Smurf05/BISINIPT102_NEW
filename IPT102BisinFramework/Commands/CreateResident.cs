using System.Data;
using Dapper;
using IPT102BisInDomain.Commands;
using IPT102BisInDomain.Models;
using IPT102BisInRepository.Interfaces;

namespace IPT102BisInFramework.Commands
{
    public class CreateResident : ICreateResident
    {
        private readonly IRepository _repository;

        public CreateResident(IRepository repository)
        {
            _repository = repository;
        }

        public async Task<int> CreateAsync(ResidentModel resident)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Code", resident.Code);
            parameters.Add("@FirstName", resident.FirstName);
            parameters.Add("@LastName", resident.LastName);
            parameters.Add("@MiddleName", resident.MiddleName);
            parameters.Add("@Gender", resident.Gender);
            parameters.Add("@DateOfBirth", resident.DateOfBirth, DbType.Date);
            parameters.Add("@CivilStatus", resident.CivilStatus);
            parameters.Add("@NewRid", dbType: DbType.Int32, direction: ParameterDirection.Output);

            await _repository.ExecuteAsync("CreateResident", parameters);

            return parameters.Get<int>("@NewRid");
        }
    }
}