namespace CliniqueAPI.Models
{
    public class Specialite
    {
        public int Id { get; set; }
        public string Libelle { get; set; } = string.Empty;
        public string? Description { get; set; }

        // Navigation
        public ICollection<Medecin> Medecins { get; set; } = new List<Medecin>();
    }
}