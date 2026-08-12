using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CliniqueAPI.Data;
using CliniqueAPI.Models;

namespace CliniqueAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ConsultationsController : ControllerBase
    {
        private readonly CliniqueDbContext _context;

        public ConsultationsController(CliniqueDbContext context)
        {
            _context = context;
        }

        // GET: api/consultations
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Consultation>>> GetConsultations()
        {
            return await _context.Consultations
                .Include(c => c.RendezVous)
                    .ThenInclude(r => r.Patient)
                .Include(c => c.RendezVous)
                    .ThenInclude(r => r.Medecin)
                .Include(c => c.Ordonnances)
                .OrderByDescending(c => c.DateConsultation)
                .ToListAsync();
        }

        // GET: api/consultations/1
        [HttpGet("{id}")]
        public async Task<ActionResult<Consultation>> GetConsultation(int id)
        {
            var consultation = await _context.Consultations
                .Include(c => c.RendezVous)
                    .ThenInclude(r => r.Patient)
                .Include(c => c.RendezVous)
                    .ThenInclude(r => r.Medecin)
                .Include(c => c.Ordonnances)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (consultation == null) return NotFound();
            return consultation;
        }

        // GET: api/consultations/patient/1
        [HttpGet("patient/{patientId}")]
        public async Task<ActionResult<IEnumerable<Consultation>>> GetConsultationsPatient(int patientId)
        {
            return await _context.Consultations
                .Include(c => c.RendezVous)
                    .ThenInclude(r => r.Medecin)
                        .ThenInclude(m => m.Specialite)
                .Include(c => c.Ordonnances)
                .Where(c => c.RendezVous.PatientId == patientId)
                .OrderByDescending(c => c.DateConsultation)
                .ToListAsync();
        }

        // POST: api/consultations
        [HttpPost]
        public async Task<ActionResult<Consultation>> CreateConsultation(Consultation consultation)
        {
            consultation.DateConsultation = DateTime.Now;

            _context.Consultations.Add(consultation);

            // Mettre à jour le statut du rendez-vous
            var rdv = await _context.RendezVous.FindAsync(consultation.RendezVousId);
            if (rdv != null) rdv.Statut = "Termine";

            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetConsultation), new { id = consultation.Id }, consultation);
        }

        // PUT: api/consultations/1
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateConsultation(int id, Consultation consultation)
        {
            if (id != consultation.Id) return BadRequest();

            _context.Entry(consultation).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}