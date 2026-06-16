using System.ComponentModel.DataAnnotations;

namespace MedicalSystem.API.DTOs
{
    public class CreatePatientDto
    {
        [Required]
        [MaxLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [MaxLength(11)]
        public string OIB { get; set; } = string.Empty;

        [Required]
        public DateTime DateOfBirth { get; set; }

        [Required]
        [MaxLength(10)]
        public string Gender { get; set; } = string.Empty;

        [MaxLength(200)]
        public string ResidenceAddress { get; set; } = string.Empty;

        [MaxLength(200)]
        public string DomicileAddress { get; set; } = string.Empty;
    }
}