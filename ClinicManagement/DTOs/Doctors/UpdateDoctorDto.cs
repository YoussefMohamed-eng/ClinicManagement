using ClinicManagement.Entities;
using System.ComponentModel.DataAnnotations;

namespace ClinicManagement.DTOs.Doctors
{
    public class UpdateDoctorDto
    {
        [Required, MaxLength(100)]
        public string FullName { get; set; } = null!;

        [Required, EmailAddress, MaxLength(100)]
        public string Email { get; set; } = null!;

        [Required, MaxLength(20)]
        public string Phone { get; set; } = null!;

        [Required, EnumDataType(typeof(DoctorTitle))]
        public DoctorTitle? Title { get; set; }

        [Range(0, 60)]
        public int YearsOfExperience { get; set; }

        [Range(1, int.MaxValue)]
        public int ClinicId { get; set; }
    }
}
