namespace CliniqueAPI.Models
{
    public class Document
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public int? ConsultationId { get; set; }
        public string Type { get; set; } = string.Empty;
        public string NomFichier { get; set; } = string.Empty;
        public string CheminFichier { get; set; } = string.Empty;
        public DateTime DateUpload { get; set; } = DateTime.Now;
        public int? UploadeParId { get; set; }

        // Navigation
        public Patient? Patient { get; set; }
        public Consultation? Consultation { get; set; }
    }
}