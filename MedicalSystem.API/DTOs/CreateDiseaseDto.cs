using System.ComponentModel.DataAnnotations;

namespace MedicalSystem.API.DTOs
{
    public class CreateDiseaseDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;
    }
}