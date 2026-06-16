using MedicalSystem.API.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MedicalSystem.API.Data;
using MedicalSystem.API.Models;

namespace MedicalSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExaminationsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        // Dozvoljeni tipovi pregleda prema zadatku
        private readonly string[] _allowedTypes =
            { "CT", "MR", "ULTRA", "EKG", "ECHO", "OKO", "DERM", "DENTA", "MAMMO", "EEG" };

        public ExaminationsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/examinations
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Examination>>> GetExaminations()
        {
            return await _context.Examinations
                .Include(e => e.Patient)
                .Include(e => e.Doctor)
                .ToListAsync();
        }

        // GET: api/examinations/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Examination>> GetExamination(int id)
        {
            var examination = await _context.Examinations
                .Include(e => e.Patient)
                .Include(e => e.Doctor)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (examination == null)
                return NotFound();

            return examination;
        }

        // GET: api/examinations/patient/5
        [HttpGet("patient/{patientId}")]
        public async Task<ActionResult<IEnumerable<Examination>>> GetByPatient(int patientId)
        {
            return await _context.Examinations
                .Where(e => e.PatientId == patientId)
                .Include(e => e.Doctor)
                .ToListAsync();
        }

        // POST: api/examinations
        [HttpPost]
        public async Task<ActionResult<Examination>> CreateExamination(CreateExaminationDto dto)
        {
            if (!_allowedTypes.Contains(dto.Type.ToUpper()))
                return BadRequest($"Tip pregleda '{dto.Type}' nije dozvoljen. Dozvoljeni tipovi: {string.Join(", ", _allowedTypes)}");

            var examination = new Examination
            {
                Type = dto.Type.ToUpper(),
                ScheduledAt = dto.ScheduledAt,
                Notes = dto.Notes,
                PatientId = dto.PatientId,
                DoctorId = dto.DoctorId
            };

            _context.Examinations.Add(examination);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetExamination), new { id = examination.Id }, examination);
        }

        // PUT: api/examinations/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateExamination(int id, CreateExaminationDto dto)
        {
            if (!_allowedTypes.Contains(dto.Type.ToUpper()))
                return BadRequest($"Tip pregleda '{dto.Type}' nije dozvoljen. Dozvoljeni tipovi: {string.Join(", ", _allowedTypes)}");

            var examination = await _context.Examinations.FindAsync(id);
            if (examination == null)
                return NotFound();

            examination.Type = dto.Type.ToUpper();
            examination.ScheduledAt = dto.ScheduledAt;
            examination.Notes = dto.Notes;
            examination.PatientId = dto.PatientId;
            examination.DoctorId = dto.DoctorId;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/examinations/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteExamination(int id)
        {
            var examination = await _context.Examinations.FindAsync(id);
            if (examination == null)
                return NotFound();

            _context.Examinations.Remove(examination);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}