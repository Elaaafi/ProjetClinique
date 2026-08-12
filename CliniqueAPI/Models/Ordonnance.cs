namespace CliniqueAPI.Models
{
    public class Ordonnance
    {
        public int Id { get; set; }
        public int ConsultationId { get; set; }
        public string Medicaments { get; set; } = string.Empty;
        public string? Instructions { get; set; }
        public DateTime DateEmission { get; set; } = DateTime.Now;
        public DateTime? DateExpiration { get; set; }
        public bool EstValide { get; set; } = true;

        // Navigation
        public Consultation? Consultation { get; set; }
    }
}