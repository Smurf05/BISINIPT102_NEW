using System;
using IPT102BisinDomain.Models;

namespace IPT102BisinFramework.Extensions
{
    public static class ResidentExtension
    {
        public static string ToFullName(this ResidentModel resident)
        {
            if (resident is null) throw new ArgumentNullException(nameof(resident));

            var middle = string.IsNullOrWhiteSpace(resident.MiddleName) ? string.Empty : $" {resident.MiddleName.Trim()}";
            return $"{resident.FirstName.Trim()}{middle} {resident.LastName.Trim()}";
        }

        public static int GetAge(this ResidentModel resident, DateOnly? today = null)
        {
            if (resident is null) throw new ArgumentNullException(nameof(resident));

            var reference = today ?? DateOnly.FromDateTime(DateTime.UtcNow);
            var age = reference.Year - resident.DateOfBirth.Year;

            if (reference < new DateOnly(reference.Year, resident.DateOfBirth.Month, resident.DateOfBirth.Day))
            {
                age--;
            }

            return age;
        }

        public static DateTime ToSqlDateTime(this DateOnly date)
        {
            // SQL Server "date" maps to DateTime with time component ignored.
            return date.ToDateTime(TimeOnly.MinValue);
        }

        public static string? NormalizeOrNull(this string? value)
        {
            if (value is null) return null;

            var trimmed = value.Trim();
            return trimmed.Length == 0 ? null : trimmed;
        }
    }
}
