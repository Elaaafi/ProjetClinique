namespace CliniqueAPI.Models
{
    public class Patient
    {
        public int Id { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Prenom { get; set; } = string.Empty;
        public DateTime DateNaissance { get; set; }
        public char Sexe { get; set; }
        public string? Telephone { get; set; }
        public string? Email { get; set; }
        public string? Adresse { get; set; }
        public string? Ville { get; set; }
        public string NumeroPatient { get; set; } = string.Empty;
        public DateTime DateInscription { get; set; } = DateTime.Now;
        public bool EstActif { get; set; } = true;

        // Navigation
        public DossierMedical? DossierMedical { get; set; }
        public ICollection<RendezVous> RendezVous { get; set; } = new List<RendezVous>();
    }
}