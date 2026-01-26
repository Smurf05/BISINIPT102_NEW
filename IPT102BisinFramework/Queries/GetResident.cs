using System;
using System.Collections.Generic;
using System.Data;
using System.Threading;
using System.Threading.Tasks;
using IPT102BisinDomain.Models;
using IPT102BisinDomain.Queries;
using Microsoft.Data.SqlClient;

namespace IPT102BisinFramework.Queries
{
    internal class GetResident : IGetResident
    {
        private readonly string _connectionString;

        public GetResident(string connectionString)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        }

        public async Task<ResidentModel?> GetByIdAsync(int residentId, CancellationToken cancellationToken = default)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);

            using var command = new SqlCommand("GetResident", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add(new SqlParameter("@ResidentId", SqlDbType.Int) { Value = residentId });
            command.Parameters.Add(new SqlParameter("@ResidentCode", SqlDbType.NVarChar, 50) { Value = DBNull.Value });

            using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleResult, cancellationToken).ConfigureAwait(false);
            if (!await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                return null;
            }

            return MapResident(reader);
        }

        public async Task<ResidentModel?> GetByCodeAsync(string residentCode, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(residentCode))
            {
                throw new ArgumentException("Value cannot be null or whitespace.", nameof(residentCode));
            }

            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);

            using var command = new SqlCommand("GetResident", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add(new SqlParameter("@ResidentId", SqlDbType.Int) { Value = DBNull.Value });
            command.Parameters.Add(new SqlParameter("@ResidentCode", SqlDbType.NVarChar, 50) { Value = residentCode });

            using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleResult, cancellationToken).ConfigureAwait(false);
            if (!await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                return null;
            }

            return MapResident(reader);
        }

        public async Task<IReadOnlyList<ResidentModel>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var results = new List<ResidentModel>();

            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);

            using var command = new SqlCommand("GetResident", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            command.Parameters.Add(new SqlParameter("@ResidentId", SqlDbType.Int) { Value = DBNull.Value });
            command.Parameters.Add(new SqlParameter("@ResidentCode", SqlDbType.NVarChar, 50) { Value = DBNull.Value });

            using var reader = await command.ExecuteReaderAsync(CommandBehavior.SequentialAccess, cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                results.Add(MapResident(reader));
            }

            return results;
        }

        private static ResidentModel MapResident(SqlDataReader reader)
        {
            var model = new ResidentModel
            {
                ResidentId = reader.GetInt32(reader.GetOrdinal("ResidentId")),
                ResidentCode = reader.GetString(reader.GetOrdinal("ResidentCode")),
                FirstName = reader.GetString(reader.GetOrdinal("FirstName")),
                LastName = reader.GetString(reader.GetOrdinal("LastName")),
                Gender = reader.GetString(reader.GetOrdinal("Gender")),
                CivilStatus = reader.GetString(reader.GetOrdinal("CivilStatus"))
            };

            var middleOrdinal = reader.GetOrdinal("MiddleName");
            model.MiddleName = reader.IsDBNull(middleOrdinal) ? null : reader.GetString(middleOrdinal);

            var dobOrdinal = reader.GetOrdinal("DateOfBirth");
            var dob = reader.GetDateTime(dobOrdinal);
            model.DateOfBirth = DateOnly.FromDateTime(dob);

            return model;
        }
    }
}
