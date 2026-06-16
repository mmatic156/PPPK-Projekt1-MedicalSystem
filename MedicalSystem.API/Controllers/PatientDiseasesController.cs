using Microsoft.AspNetCore.Mvc;
using MedicalSystem.API.DTOs;
using Microsoft.EntityFrameworkCore;
using MedicalSystem.API.Data;
using MedicalSystem.API.Models;

namespace MedicalSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientDiseasesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PatientDiseasesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/patientdiseases
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PatientDisease>>> GetPatientDiseases()
        {
            return await _context.PatientDiseases
                .Include(pd => pd.Patient)
                .Include(pd => pd.Disease)
                .Include(pd => pd.Medications)
                .ToListAsync();
        }

        // GET: api/patientdiseases/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PatientDisease>> GetPatientDisease(int id)
        {
            var patientDisease = await _context.PatientDiseases
                .Include(pd => pd.Patient)
                .Include(pd => pd.Disease)
                .Include(pd => pd.Medications)
                .FirstOrDefaultAsync(pd => pd.Id == id);

            if (patientDisease == null)
                return NotFound();

            return patientDisease;
        }

        // GET: api/patientdiseases/patient/5
        [HttpGet("patient/{patientId}")]
        public async Task<ActionResult<IEnumerable<PatientDisease>>> GetByPatient(int patientId)
        {
            return await _context.PatientDiseases
                .Where(pd => pd.PatientId == patientId)
                .Include(pd => pd.Disease)
                .Include(pd => pd.Medications)
                .ToListAsync();
        }

        // POST: api/patientdiseases
        [HttpPost]
        public async Task<ActionResult<PatientDisease>> CreatePatientDisease(CreatePatientDiseaseDto dto)
        {
            var patientDisease = new PatientDisease
            {
                PatientId = dto.PatientId,
                DiseaseId = dto.DiseaseId,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate
            };

            _context.PatientDiseases.Add(patientDisease);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetPatientDisease), new { id = patientDisease.Id }, patientDisease);
        }

        // PUT: api/patientdiseases/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePatientDisease(int id, CreatePatientDiseaseDto dto)
        {
            var patientDisease = await _context.PatientDiseases.FindAsync(id);
            if (patientDisease == null)
                return NotFound();

            patientDisease.PatientId = dto.PatientId;
            patientDisease.DiseaseId = dto.DiseaseId;
            patientDisease.StartDate = dto.StartDate;
            patientDisease.EndDate = dto.EndDate;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/patientdiseases/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePatientDisease(int id)
        {
            var patientDisease = await _context.PatientDiseases.FindAsync(id);
            if (patientDisease == null)
                return NotFound();

            _context.PatientDiseases.Remove(patientDisease);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}