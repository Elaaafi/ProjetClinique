namespace CliniqueAPI.Models
{
    public class RendezVous
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public int MedecinId { get; set; }
        public DateTime DateHeure { get; set; }
        public int Duree { get; set; } = 30;
        public string? Motif { get; set; }
        public string Statut { get; set; } = "Planifie";
        public string? Notes { get; set; }
        public DateTime DateCreation { get; set; } = DateTime.Now;
        public int? CreePar { get; set; }

        // Navigation
        public Patient? Patient { get; set; }
        public Medecin? Medecin { get; set; }
        public Consultation? Consultation { get; set; }
    }
}