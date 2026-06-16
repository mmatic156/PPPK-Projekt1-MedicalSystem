using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MedicalSystem.API.Models
{
    public class PatientDisease
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public int PatientId { get; set; }

        [ForeignKey("PatientId")]
        public Patient Patient { get; set; } = null!;

        [Required]
        public int DiseaseId { get; set; }

        [ForeignKey("DiseaseId")]
        public Disease Disease { get; set; } = null!;

        [Required]
        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        // Navigacijska svojstva
        public ICollection<Medication> Medications { get; set; } = new List<Medication>();
    }
}