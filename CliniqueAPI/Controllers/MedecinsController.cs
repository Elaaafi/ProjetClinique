using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CliniqueAPI.Data;
using CliniqueAPI.Models;

namespace CliniqueAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MedecinsController : ControllerBase
    {
        private readonly CliniqueDbContext _context;

        public MedecinsController(CliniqueDbContext context)
        {
            _context = context;
        }

        // GET: api/medecins
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Medecin>>> GetMedecins()
        {
            return await _context.Medecins
                .Include(m => m.Specialite)
                .Where(m => m.EstActif)
                .ToListAsync();
        }

        // GET: api/medecins/1
        [HttpGet("{id}")]
        public async Task<ActionResult<Medecin>> GetMedecin(int id)
        {
            var medecin = await _context.Medecins
                .Include(m => m.Specialite)
                .Include(m => m.Disponibilites)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (medecin == null) return NotFound();
            return medecin;
        }

        // GET: api/medecins/1/rendezvous
        [HttpGet("{id}/rendezvous")]
        public async Task<ActionResult<IEnumerable<RendezVous>>> GetRendezVousMedecin(int id)
        {
            return await _context.RendezVous
                .Include(r => r.Patient)
                .Where(r => r.MedecinId == id && r.DateHeure >= DateTime.Today)
                .OrderBy(r => r.DateHeure)
                .ToListAsync();
        }

        // POST: api/medecins
        [HttpPost]
        public async Task<ActionResult<Medecin>> CreateMedecin(Medecin medecin)
        {
            _context.Medecins.Add(medecin);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetMedecin), new { id = medecin.Id }, medecin);
        }

        // PUT: api/medecins/1
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMedecin(int id, Medecin medecin)
        {
            if (id != medecin.Id) return BadRequest();

            _context.Entry(medecin).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/medecins/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMedecin(int id)
        {
            var medecin = await _context.Medecins.FindAsync(id);
            if (medecin == null) return NotFound();

            medecin.EstActif = false; // Soft delete
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}