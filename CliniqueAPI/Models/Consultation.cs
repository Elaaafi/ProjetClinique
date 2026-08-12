namespace CliniqueAPI.Models
{
    public class Consultation
    {
        public int Id { get; set; }
        public int RendezVousId { get; set; }
        public string Diagnostic { get; set; } = string.Empty;
        public string? Traitement { get; set; }
        public string? Observations { get; set; }
        public decimal? PoidsMkg { get; set; }
        public decimal? TailleM { get; set; }
        public string? Tension { get; set; }
        public decimal? Temperature { get; set; }
        public DateTime DateConsultation { get; set; } = DateTime.Now;

        // Navigation
        public RendezVous? RendezVous { get; set; }
        public ICollection<Ordonnance> Ordonnances { get; set; } = new List<Ordonnance>();
    }
}