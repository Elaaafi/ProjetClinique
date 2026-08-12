using Microsoft.EntityFrameworkCore;
using CliniqueAPI.Models;

namespace CliniqueAPI.Data
{
    public class CliniqueDbContext : DbContext
    {
        public CliniqueDbContext(DbContextOptions<CliniqueDbContext> options)
            : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Medecin> Medecins { get; set; }
        public DbSet<Specialite> Specialites { get; set; }
        public DbSet<RendezVous> RendezVous { get; set; }
        public DbSet<Consultation> Consultations { get; set; }
        public DbSet<Ordonnance> Ordonnances { get; set; }
        public DbSet<DossierMedical> DossiersMedicaux { get; set; }
        public DbSet<Disponibilite> Disponibilites { get; set; }
        public DbSet<Document> Documents { get; set; }
    }
}