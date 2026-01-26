using System;
using System.Data;
using System.Threading;
using System.Threading.Tasks;
using IPT102BisinDomain.Commands;
using Microsoft.Data.SqlClient;

namespace IPT102BisinFramework.Commands
{
    internal class DeleteResident : IDeleteResident
    {
        private readonly string _connectionString;

        public DeleteResident(string connectionString)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        }

        public async Task<bool> DeleteAsync(int residentId, CancellationToken cancellationToken = default)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);

            using var command = new SqlCommand("DeleteResident", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add(new SqlParameter("@ResidentId", SqlDbType.Int) { Value = residentId });

            var rowsAffected = await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
            return rowsAffected > 0;
        }
    }
}
