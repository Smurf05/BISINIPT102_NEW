using System;
using System.Data;
using System.Threading;
using System.Threading.Tasks;
using IPT102BisinDomain.Commands;
using Microsoft.Data.SqlClient;

namespace IPT102BisinFramework.Commands
{
    internal class CreateResident : ICreateResident
    {
        private readonly string _connectionString;

        public CreateResident(string connectionString)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        }

        public async Task<int> CreateAsync(
            string residentCode,
            string firstName,
            string lastName,
            string? middleName,
            string gender,
            DateOnly dateOfBirth,
            string civilStatus,
            CancellationToken cancellationToken = default)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);

            using var command = new SqlCommand("CreateResident", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add(new SqlParameter("@ResidentCode", SqlDbType.NVarChar, 50) { Value = residentCode });
            command.Parameters.Add(new SqlParameter("@FirstName", SqlDbType.NVarChar, 100) { Value = firstName });
            command.Parameters.Add(new SqlParameter("@LastName", SqlDbType.NVarChar, 100) { Value = lastName });
            command.Parameters.Add(new SqlParameter("@MiddleName", SqlDbType.NVarChar, 100) { Value = (object?)middleName ?? DBNull.Value });
            command.Parameters.Add(new SqlParameter("@Gender", SqlDbType.NVarChar, 20) { Value = gender });
            command.Parameters.Add(new SqlParameter("@DateOfBirth", SqlDbType.Date) { Value = dateOfBirth.ToDateTime(TimeOnly.MinValue) });
            command.Parameters.Add(new SqlParameter("@CivilStatus", SqlDbType.NVarChar, 50) { Value = civilStatus });

            var idParam = new SqlParameter("@NewResidentId", SqlDbType.Int) { Direction = ParameterDirection.Output };
            command.Parameters.Add(idParam);

            await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);

            if (idParam.Value is int newId && newId > 0)
            {
                return newId;
            }

            command.Parameters.Remove(idParam);
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "CreateResident";
            var scalarResult = await command.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false);

            return scalarResult is int id ? id : Convert.ToInt32(scalarResult);
        }
    }
}
