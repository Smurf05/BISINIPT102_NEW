using System;
using System.Globalization;

namespace IPT102BisinFramework.Extensions
{
    public static class StringExtension
    {
        public static string? NormalizeOrNull(this string? value)
        {
            if (value is null)
            {
                return null;
            }

            var trimmed = value.Trim();
            return trimmed.Length == 0 ? null : trimmed;
        }

        public static string TrimSafe(this string? value)
        {
            return value?.Trim() ?? string.Empty;
        }

        public static bool EqualsIgnoreCase(this string? left, string? right)
        {
            return string.Equals(left, right, StringComparison.OrdinalIgnoreCase);
        }

        public static string ToTitleCase(this string? value, CultureInfo? culture = null)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            var ci = culture ?? CultureInfo.CurrentCulture;
            return ci.TextInfo.ToTitleCase(value.Trim().ToLower(ci));
        }
    }
}
