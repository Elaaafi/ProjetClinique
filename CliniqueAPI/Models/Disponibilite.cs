namespace CliniqueAPI.Models
{
    public class Disponibilite
    {
        public int Id { get; set; }
        public int MedecinId { get; set; }
        public int JourSemaine { get; set; }
        public TimeOnly HeureDebut { get; set; }
        public TimeOnly HeureFin { get; set; }
        public bool EstActif { get; set; } = true;

        // Navigation
        public Medecin? Medecin { get; set; }
    }
}