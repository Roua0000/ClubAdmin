using ClubAdmin.Models;
using Microsoft.EntityFrameworkCore;

namespace ClubAdmin.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Membre> Membres => Set<Membre>();
        public DbSet<Paiement> Paiements => Set<Paiement>();
        public DbSet<Facture> Factures => Set<Facture>();
        public DbSet<Ressource> Ressources => Set<Ressource>();
        public DbSet<Club> Clubs => Set<Club>();
        public DbSet<MembreClub> MembreClubs => Set<MembreClub>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Paiement>()
                .Property(p => p.Montant)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Facture>()
                .Property(f => f.Montant)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Club>()
                .Property(c => c.Nom)
                .HasMaxLength(120);

            modelBuilder.Entity<Club>()
                .Property(c => c.Couleur)
                .HasMaxLength(20);

            modelBuilder.Entity<Facture>()
                .HasIndex(f => f.PaiementId)
                .IsUnique();

            modelBuilder.Entity<MembreClub>()
                .HasIndex(mc => new { mc.MembreId, mc.ClubId })
                .IsUnique();

            modelBuilder.Entity<Paiement>()
                .HasOne(p => p.Facture)
                .WithOne(f => f.Paiement)
                .HasForeignKey<Facture>(f => f.PaiementId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Paiement>()
                .HasOne(p => p.Club)
                .WithMany()
                .HasForeignKey(p => p.ClubId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Ressource>()
                .HasOne(r => r.Membre)
                .WithMany(m => m.Ressources)
                .HasForeignKey(r => r.MembreId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Ressource>()
                .HasOne(r => r.Club)
                .WithMany(c => c.Ressources)
                .HasForeignKey(r => r.ClubId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<MembreClub>()
                .HasOne(mc => mc.Membre)
                .WithMany(m => m.MembreClubs)
                .HasForeignKey(mc => mc.MembreId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<MembreClub>()
                .HasOne(mc => mc.Club)
                .WithMany(c => c.MembreClubs)
                .HasForeignKey(mc => mc.ClubId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Club>().HasData(
                new Club { ClubId = 1, Nom = "Club Robotique", Description = "Robotique et automatisation", Couleur = "#185FA5", Actif = true },
                new Club { ClubId = 2, Nom = "Club Musique", Description = "Musique et arts sonores", Couleur = "#854F0B", Actif = true },
                new Club { ClubId = 3, Nom = "Club AI", Description = "Intelligence artificielle", Couleur = "#534AB7", Actif = true },
                new Club { ClubId = 4, Nom = "Club Marketing", Description = "Marketing et communication", Couleur = "#0F6E56", Actif = true }
            );
        }
    }
}
