using Microsoft.EntityFrameworkCore;

public class HopitalContext : DbContext
{
    public DbSet<Patient> Patients { get; set; }
    public DbSet<DossierMedical> DossierMedicaux { get; set; }
    public DbSet<Medecin> Medecins { get; set; }
    public DbSet<Ordonance> Ordonances { get; set; }
    public DbSet<RendezVous> RendezVous { get; set; }
    public DbSet<Utilisateur> Utilisateurs { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        string datapath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "hopital.db");
        optionsBuilder.UseSqlite($"Data Source={datapath}");
        optionsBuilder.UseLazyLoadingProxies();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configure primary key for RendezVous
        modelBuilder.Entity<RendezVous>()
            .HasKey(r => r.RenderVousId);

        // Configuration de la relation 1-1 Patient et Dossiermedical
        modelBuilder.Entity<Patient>()
        .HasOne(p => p.DossierMedical)
        .WithOne(d => d.Patient)
        .HasForeignKey<DossierMedical>(d => d.PatientId)
        .OnDelete(DeleteBehavior.Cascade);
        // configuration de la realtion 1-N patient et rendez vous
        modelBuilder.Entity<Patient>()
        .HasMany(p => p.RendezVous)
        .WithOne(r => r.Patient)
        .HasForeignKey(r => r.PatientId)
        .OnDelete(DeleteBehavior.Cascade);
        // configuration pour la relation 1-N Medecin et RendezVous
        modelBuilder.Entity<Medecin>()
        .HasMany(m => m.RendezVous)
        .WithOne(r => r.Medecin)
        .HasForeignKey(r => r.MedecinId)
        .OnDelete(DeleteBehavior.Restrict);

        // Configutation de la realtion optionnelle RendezVous et Ordonnance
        modelBuilder.Entity<RendezVous>()
        .HasOne(r => r.Ordonance)
        .WithOne(o => o.RendezVous)
        .HasForeignKey<Ordonance>(o =>o.RenderVousId)
        .OnDelete(DeleteBehavior.SetNull);
    }

}