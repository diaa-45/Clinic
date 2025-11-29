namespace Clinic.DTOs
{
    public class CreatePatientDto
    {
        public string Name { get; set; } = null!;
        public DateTime? BirthDate { get; set; }
        public string? Phone { get; set; }
    }
}
