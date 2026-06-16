using MedicalSystem.API.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MedicalSystem.API.Data;
using MedicalSystem.API.Models;

namespace MedicalSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DiseasesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DiseasesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/diseases
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Disease>>> GetDiseases()
        {
            return await _context.Diseases
                .Include(d => d.PatientDiseases)
                .ToListAsync();
        }

        // GET: api/diseases/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Disease>> GetDisease(int id)
        {
            var disease = await _context.Diseases
                .Include(d => d.PatientDiseases)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (disease == null)
                return NotFound();

            return disease;
        }

        // POST: api/diseases
        [HttpPost]
        public async Task<ActionResult<Disease>> CreateDisease(CreateDiseaseDto dto)
        {
            var disease = new Disease
            {
                Name = dto.Name,
                Description = dto.Description
            };

            _context.Diseases.Add(disease);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetDisease), new { id = disease.Id }, disease);
        }

        // PUT: api/diseases/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDisease(int id, CreateDiseaseDto dto)
        {
            var disease = await _context.Diseases.FindAsync(id);
            if (disease == null)
                return NotFound();

            disease.Name = dto.Name;
            disease.Description = dto.Description;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/diseases/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDisease(int id)
        {
            var disease = await _context.Diseases.FindAsync(id);
            if (disease == null)
                return NotFound();

            _context.Diseases.Remove(disease);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}