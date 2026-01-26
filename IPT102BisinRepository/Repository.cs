using System.Data;
using System.Threading;
using System.Threading.Tasks;
using Dapper;
using IPT102BisinDomain.Models;
using IPT102BisinRepository.Interfaces;
using IPT102BisinRepository.TypeHandlers;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace IPT102BisinRepository
{
    public class Repository<T> : IRepository<T>
    {
        private static bool _typeHandlersRegistered;
        private readonly string _connectionString;

        static Repository()
        {
            if (!_typeHandlersRegistered)
            {
                SqlMapper.AddTypeHandler(new DateOnlyTypeHandler());
                _typeHandlersRegistered = true;
            }
        }

        public Repository(IConfiguration configuration, string connectionStringName = "DefaultConnection")
        {
            var cs = configuration.GetSection("ConnectionStrings")[connectionStringName];
            _connectionString = string.IsNullOrWhiteSpace(cs)
                ? throw new System.ArgumentException($"Connection string '{connectionStringName}' not found.", nameof(connectionStringName))
                : cs;
        }

        public Repository(string connectionString)
        {
            _connectionString = !string.IsNullOrWhiteSpace(connectionString)
                ? connectionString
                : throw new System.ArgumentNullException(nameof(connectionString));
        }

        public async Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            if (typeof(T) == typeof(ResidentModel))
            {
                await using var connection = new SqlConnection(_connectionString);
                var result = await connection.QuerySingleOrDefaultAsync<ResidentModel>(
                    new CommandDefinition(
                        "GetResident",
                        new { ResidentId = id, ResidentCode = (string?)null },
                        commandType: CommandType.StoredProcedure,
                        cancellationToken: cancellationToken));
                return (T?)(object?)result;
            }

            throw new System.NotSupportedException($"GetByIdAsync is not supported for type {typeof(T).Name}.");
        }

        public async Task<int> CreateAsync(T entity, CancellationToken cancellationToken = default)
        {
            if (entity is ResidentModel r)
            {
                await using var connection = new SqlConnection(_connectionString);
                var created = await connection.QuerySingleAsync<ResidentModel>(
                    new CommandDefinition(
                        "CreateResident",
                        new
                        {
                            r.ResidentCode,
                            r.FirstName,
                            r.LastName,
                            r.MiddleName,
                            r.Gender,
                            DateOfBirth = r.DateOfBirth, // handled by DateOnlyTypeHandler
                            r.CivilStatus
                        },
                        commandType: CommandType.StoredProcedure,
                        cancellationToken: cancellationToken));
                return created.ResidentId;
            }

            throw new System.NotSupportedException($"CreateAsync is not supported for type {typeof(T).Name}.");
        }

        public async Task<bool> UpdateAsync(T entity, CancellationToken cancellationToken = default)
        {
            if (entity is ResidentModel r)
            {
                await using var connection = new SqlConnection(_connectionString);
                var updated = await connection.QuerySingleOrDefaultAsync<ResidentModel>(
                    new CommandDefinition(
                        "UpdateResident",
                        new
                        {
                            r.ResidentId,
                            r.ResidentCode,
                            r.FirstName,
                            r.LastName,
                            r.MiddleName,
                            r.Gender,
                            DateOfBirth = r.DateOfBirth, // handled by DateOnlyTypeHandler
                            r.CivilStatus
                        },
                        commandType: CommandType.StoredProcedure,
                        cancellationToken: cancellationToken));
                return updated is not null;
            }

            throw new System.NotSupportedException($"UpdateAsync is not supported for type {typeof(T).Name}.");
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            if (typeof(T) == typeof(ResidentModel))
            {
                await using var connection = new SqlConnection(_connectionString);
                var affected = await connection.ExecuteAsync(
                    new CommandDefinition(
                        "DeleteResident",
                        new { ResidentId = id },
                        commandType: CommandType.StoredProcedure,
                        cancellationToken: cancellationToken));
                return affected > 0;
            }

            throw new System.NotSupportedException($"DeleteAsync is not supported for type {typeof(T).Name}.");
        }
    }
}
