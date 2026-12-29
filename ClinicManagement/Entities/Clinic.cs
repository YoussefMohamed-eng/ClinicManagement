namespace ClinicManagement.Entities
{
    public class Clinic : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Speciality { get; set; } = null!;
        public string Location { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public bool ISActive { get; set; }
        public ICollection<Doctor> Doctors { get; set; } = [];
    }
}
