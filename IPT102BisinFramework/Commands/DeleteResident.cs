using IPT102BisInDomain.Commands;
using IPT102BisInRepository.Interfaces;

namespace IPT102BisInFramework.Commands
{
    public class DeleteResident : IDeleteResident
    {
        private readonly IRepository _repository;

        public DeleteResident(IRepository repository)
        {
            _repository = repository;
        }

        public async Task DeleteAsync(int id)
        {
            await _repository.ExecuteAsync("DeleteResident", new { Rid = id });
        }
    }
}