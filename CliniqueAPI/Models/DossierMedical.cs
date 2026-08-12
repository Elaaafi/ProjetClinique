namespace CliniqueAPI.Models
{
    public class DossierMedical
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public string? GroupeSanguin { get; set; }
        public string? Allergies { get; set; }
        public string? Antecedents { get; set; }
        public string? MaladiesChroniques { get; set; }
        public string? Notes { get; set; }
        public DateTime DateCreation { get; set; } = DateTime.Now;
        public DateTime? DateModification { get; set; }

        // Navigation
        public Patient? Patient { get; set; }
    }
}