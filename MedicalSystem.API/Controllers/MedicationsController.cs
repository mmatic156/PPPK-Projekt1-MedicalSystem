using MedicalSystem.API.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MedicalSystem.API.Data;
using MedicalSystem.API.Models;

namespace MedicalSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MedicationsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public MedicationsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/medications
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Medication>>> GetMedications()
        {
            return await _context.Medications
                .Include(m => m.Patient)
                .Include(m => m.PatientDisease)
                    .ThenInclude(pd => pd.Disease)
                .ToListAsync();
        }

        // GET: api/medications/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Medication>> GetMedication(int id)
        {
            var medication = await _context.Medications
                .Include(m => m.Patient)
                .Include(m => m.PatientDisease)
                    .ThenInclude(pd => pd.Disease)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (medication == null)
                return NotFound();

            return medication;
        }

        // GET: api/medications/patient/5
        [HttpGet("patient/{patientId}")]
        public async Task<ActionResult<IEnumerable<Medication>>> GetByPatient(int patientId)
        {
            return await _context.Medications
                .Where(m => m.PatientId == patientId)
                .Include(m => m.PatientDisease)
                    .ThenInclude(pd => pd.Disease)
                .ToListAsync();
        }

        // POST: api/medications
        [HttpPost]
        public async Task<ActionResult<Medication>> CreateMedication(CreateMedicationDto dto)
        {
            var medication = new Medication
            {
                Name = dto.Name,
                Dosage = dto.Dosage,
                DosageUnit = dto.DosageUnit,
                Frequency = dto.Frequency,
                PatientId = dto.PatientId,
                PatientDiseaseId = dto.PatientDiseaseId
            };

            _context.Medications.Add(medication);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetMedication), new { id = medication.Id }, medication);
        }

        // PUT: api/medications/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMedication(int id, CreateMedicationDto dto)
        {
            var medication = await _context.Medications.FindAsync(id);
            if (medication == null)
                return NotFound();

            medication.Name = dto.Name;
            medication.Dosage = dto.Dosage;
            medication.DosageUnit = dto.DosageUnit;
            medication.Frequency = dto.Frequency;
            medication.PatientId = dto.PatientId;
            medication.PatientDiseaseId = dto.PatientDiseaseId;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/medications/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMedication(int id)
        {
            var medication = await _context.Medications.FindAsync(id);
            if (medication == null)
                return NotFound();

            _context.Medications.Remove(medication);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}