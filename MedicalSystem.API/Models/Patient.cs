using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MedicalSystem.API.Models
{
    public class Patient
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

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

        // Navigacijska svojstva
        public ICollection<PatientDisease> PatientDiseases { get; set; } = new List<PatientDisease>();
        public ICollection<Medication> Medications { get; set; } = new List<Medication>();
        public ICollection<Examination> Examinations { get; set; } = new List<Examination>();
    }
}