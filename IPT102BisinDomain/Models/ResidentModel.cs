using System;

namespace IPT102BisinDomain.Models
{
    public class ResidentModel
    {
        public int ResidentId { get; set; }
        public string ResidentCode { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? MiddleName { get; set; }
        public string Gender { get; set; } = string.Empty;
        public DateOnly DateOfBirth { get; set; }
        public string CivilStatus { get; set; } = string.Empty;
    }
}
