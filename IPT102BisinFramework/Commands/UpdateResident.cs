using System;
using System.Data;
using System.Threading;
using System.Threading.Tasks;
using IPT102BisinDomain.Commands;
using Microsoft.Data.SqlClient;

namespace IPT102BisinFramework.Commands
{
    internal class UpdateResident : IUpdateResident
    {
        private readonly string _connectionString;

        public UpdateResident(string connectionString)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        }

        public async Task<bool> UpdateAsync(
            int residentId,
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

            using var command = new SqlCommand("UpdateResident", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add(new SqlParameter("@ResidentId", SqlDbType.Int) { Value = residentId });
            command.Parameters.Add(new SqlParameter("@ResidentCode", SqlDbType.NVarChar, 50) { Value = residentCode });
            command.Parameters.Add(new SqlParameter("@FirstName", SqlDbType.NVarChar, 100) { Value = firstName });
            command.Parameters.Add(new SqlParameter("@LastName", SqlDbType.NVarChar, 100) { Value = lastName });
            command.Parameters.Add(new SqlParameter("@MiddleName", SqlDbType.NVarChar, 100) { Value = (object?)middleName ?? DBNull.Value });
            command.Parameters.Add(new SqlParameter("@Gender", SqlDbType.NVarChar, 20) { Value = gender });
            command.Parameters.Add(new SqlParameter("@DateOfBirth", SqlDbType.Date) { Value = dateOfBirth.ToDateTime(TimeOnly.MinValue) });
            command.Parameters.Add(new SqlParameter("@CivilStatus", SqlDbType.NVarChar, 50) { Value = civilStatus });

            var rowsAffected = await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
            return rowsAffected > 0;
        }
    }
}
