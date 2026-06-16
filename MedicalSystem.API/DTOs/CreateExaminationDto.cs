using System.ComponentModel.DataAnnotations;

namespace MedicalSystem.API.DTOs
{
    public class CreateExaminationDto
    {
        [Required]
        [MaxLength(10)]
        public string Type { get; set; } = string.Empty;

        [Required]
        public DateTime ScheduledAt { get; set; }

        [MaxLength(500)]
        public string Notes { get; set; } = string.Empty;

        [Required]
        public int PatientId { get; set; }

        [Required]
        public int DoctorId { get; set; }
    }
}