namespace CliniqueAPI.Models
{
    public class Medecin
    {
        public int Id { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Prenom { get; set; } = string.Empty;
        public string NumeroOrdre { get; set; } = string.Empty;
        public string? Telephone { get; set; }
        public int ConsultationDuree { get; set; } = 30;
        public bool EstActif { get; set; } = true;
        public int UserId { get; set; }
        public int SpecialiteId { get; set; }

        // Navigation
        public User? User { get; set; }
        public Specialite? Specialite { get; set; }
        public ICollection<RendezVous> RendezVous { get; set; } = new List<RendezVous>();
        public ICollection<Disponibilite> Disponibilites { get; set; } = new List<Disponibilite>();
    }
}