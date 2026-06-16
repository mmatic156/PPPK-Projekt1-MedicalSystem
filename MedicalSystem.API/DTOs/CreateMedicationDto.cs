using System.ComponentModel.DataAnnotations;

namespace MedicalSystem.API.DTOs
{
    public class CreateMedicationDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Dosage { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string DosageUnit { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Frequency { get; set; } = string.Empty;

        [Required]
        public int PatientId { get; set; }

        [Required]
        public int PatientDiseaseId { get; set; }
    }
}