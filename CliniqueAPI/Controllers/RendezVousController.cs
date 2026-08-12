using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CliniqueAPI.Data;
using CliniqueAPI.Models;

namespace CliniqueAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RendezVousController : ControllerBase
    {
        private readonly CliniqueDbContext _context;

        public RendezVousController(CliniqueDbContext context)
        {
            _context = context;
        }

        // GET: api/rendezvous
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RendezVous>>> GetRendezVous()
        {
            return await _context.RendezVous
                .Include(r => r.Patient)
                .Include(r => r.Medecin)
                    .ThenInclude(m => m.Specialite)
                .OrderBy(r => r.DateHeure)
                .ToListAsync();
        }

        // GET: api/rendezvous/1
        [HttpGet("{id}")]
        public async Task<ActionResult<RendezVous>> GetRendezVous(int id)
        {
            var rdv = await _context.RendezVous
                .Include(r => r.Patient)
                .Include(r => r.Medecin)
                    .ThenInclude(m => m.Specialite)
                .Include(r => r.Consultation)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (rdv == null) return NotFound();
            return rdv;
        }

        // GET: api/rendezvous/today
        [HttpGet("today")]
        public async Task<ActionResult<IEnumerable<RendezVous>>> GetRendezVousAujourdhui()
        {
            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);

            return await _context.RendezVous
                .Include(r => r.Patient)
                .Include(r => r.Medecin)
                .Where(r => r.DateHeure >= today && r.DateHeure < tomorrow)
                .OrderBy(r => r.DateHeure)
                .ToListAsync();
        }

        // GET: api/rendezvous/patient/1
        [HttpGet("patient/{patientId}")]
        public async Task<ActionResult<IEnumerable<RendezVous>>> GetRendezVousPatient(int patientId)
        {
            return await _context.RendezVous
                .Include(r => r.Medecin)
                    .ThenInclude(m => m.Specialite)
                .Where(r => r.PatientId == patientId)
                .OrderByDescending(r => r.DateHeure)
                .ToListAsync();
        }

        // POST: api/rendezvous
        [HttpPost]
        public async Task<ActionResult<RendezVous>> CreateRendezVous(RendezVous rdv)
        {
            // Vérifier si le médecin est disponible à ce créneau
            var conflit = await _context.RendezVous.AnyAsync(r =>
                r.MedecinId == rdv.MedecinId &&
                r.DateHeure == rdv.DateHeure &&
                r.Statut != "Annule");

            if (conflit)
                return BadRequest("Ce médecin a déjà un rendez-vous à cette heure.");

            rdv.DateCreation = DateTime.Now;
            rdv.Statut = "Planifie";

            _context.RendezVous.Add(rdv);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetRendezVous), new { id = rdv.Id }, rdv);
        }

        // PUT: api/rendezvous/1
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRendezVous(int id, RendezVous rdv)
        {
            if (id != rdv.Id) return BadRequest();

            _context.Entry(rdv).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // PATCH: api/rendezvous/1/statut
        [HttpPatch("{id}/statut")]
        public async Task<IActionResult> UpdateStatut(int id, [FromBody] string statut)
        {
            var rdv = await _context.RendezVous.FindAsync(id);
            if (rdv == null) return NotFound();

            rdv.Statut = statut;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/rendezvous/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRendezVous(int id)
        {
            var rdv = await _context.RendezVous.FindAsync(id);
            if (rdv == null) return NotFound();

            rdv.Statut = "Annule";
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}