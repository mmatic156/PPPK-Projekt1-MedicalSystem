using System.ComponentModel.DataAnnotations;

namespace MedicalSystem.API.DTOs
{
    public class CreatePatientDiseaseDto
    {
        [Required]
        public int PatientId { get; set; }

        [Required]
        public int DiseaseId { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }
    }
}