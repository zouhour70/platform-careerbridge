using Microsoft.EntityFrameworkCore;
using app.Commun.Models;
using app.demandeur.Models;
using app.employeur.Models;
using app.Models;

namespace app.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Candidat> Candidats { get; set; }
        public DbSet<Recruteur> Recruteurs { get; set; }
        public DbSet<Offre> Offres { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<SousCategory> SousCategories { get; set; }
        public DbSet<Candidature> Candidatures { get; set; }
        public virtual DbSet<Administrateur> Administrateurs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure composite key for Candidature
            modelBuilder.Entity<Candidature>()
                .HasKey(c => new { c.OffreId, c.CandidatId });

            // Configure relationships for Candidature
            modelBuilder.Entity<Candidature>()
                .HasOne(c => c.Offre)
                .WithMany(o => o.Candidatures)
                .HasForeignKey(c => c.OffreId);

            modelBuilder.Entity<Candidature>()
                .HasOne(c => c.Candidat)
                .WithMany(c => c.Candidatures)
                .HasForeignKey(c => c.CandidatId);

            modelBuilder.Entity<Administrateur>(entity =>
            {
                // Define the primary key
                entity.HasKey(e => e.Id);

                // Map to the "Administrateur" table
                entity.ToTable("Administrateur");

                // Configure property constraints
                entity.Property(e => e.Email).HasMaxLength(255);
                entity.Property(e => e.Nom).HasMaxLength(255);
                entity.Property(e => e.Prenom).HasMaxLength(255);
            });
        }
    }
}