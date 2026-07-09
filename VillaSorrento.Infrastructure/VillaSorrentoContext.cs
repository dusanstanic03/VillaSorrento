using Microsoft.EntityFrameworkCore;
using VillaSorrento.Domain.Entities;

namespace VillaSorrento.Infrastructure;

public class VillaSorrentoContext : DbContext
{
    public VillaSorrentoContext(DbContextOptions<VillaSorrentoContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<TipSobe> TipoviSoba => Set<TipSobe>();
    public DbSet<Soba> Sobe => Set<Soba>();
    public DbSet<Usluga> Usluge => Set<Usluga>();
    public DbSet<Gost> Gosti => Set<Gost>();
    public DbSet<Rezervacija> Rezervacije => Set<Rezervacija>();
    public DbSet<StavkaRezervacije> StavkeRezervacije => Set<StavkaRezervacije>();
    public DbSet<Placanje> Placanja => Set<Placanje>();
    public DbSet<Proizvod> Proizvodi => Set<Proizvod>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("app_user");
            entity.HasKey(x => x.IdUser);
            entity.HasIndex(x => x.Username).IsUnique();
            entity.Property(x => x.Username).IsRequired().HasMaxLength(100);
            entity.Property(x => x.Password).IsRequired().HasMaxLength(200);
            entity.Property(x => x.Uloga).IsRequired().HasMaxLength(30);
            entity.Property(x => x.BrojIsprave).IsRequired().HasMaxLength(50);
            entity.Property(x => x.BrojTelefona).IsRequired().HasMaxLength(50);
        });

        modelBuilder.Entity<TipSobe>(entity =>
        {
            entity.HasKey(x => x.IdTipSobe);
            entity.HasIndex(x => x.Naziv).IsUnique();
            entity.Property(x => x.Naziv).IsRequired().HasMaxLength(100);
            entity.Property(x => x.Opis).IsRequired().HasMaxLength(1000);
        });

        modelBuilder.Entity<Soba>(entity =>
        {
            entity.HasKey(x => x.IdSoba);
            entity.Property(x => x.Opis).IsRequired().HasMaxLength(1000);
            entity.Property(x => x.JedinicaMere).IsRequired().HasMaxLength(30);
            entity.Property(x => x.SlikaUrl).IsRequired().HasMaxLength(500);
            entity.HasOne(x => x.TipSobe)
                .WithMany(x => x.Sobe)
                .HasForeignKey(x => x.TipSobeId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Usluga>(entity =>
        {
            entity.HasKey(x => x.IdUsluga);
            entity.HasIndex(x => x.Naziv).IsUnique();
            entity.Property(x => x.Naziv).IsRequired().HasMaxLength(100);
            entity.Property(x => x.Opis).IsRequired().HasMaxLength(1000);
        });

        modelBuilder.Entity<Gost>(entity =>
        {
            entity.HasKey(x => x.IdGost);
            entity.HasIndex(x => x.BrojIsprave).IsUnique();
            entity.Property(x => x.Ime).IsRequired().HasMaxLength(100);
            entity.Property(x => x.Prezime).IsRequired().HasMaxLength(100);
            entity.Property(x => x.BrojIsprave).IsRequired().HasMaxLength(50);
            entity.Property(x => x.BrojTelefona).IsRequired().HasMaxLength(50);
        });

        modelBuilder.Entity<Rezervacija>(entity =>
        {
            entity.HasKey(x => x.IdRezervacija);
            entity.HasOne(x => x.User)
                .WithMany(x => x.Rezervacije)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<StavkaRezervacije>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasOne(x => x.Rezervacija)
                .WithMany(x => x.StavkeRezervacije)
                .HasForeignKey(x => x.RezervacijaId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.Soba)
                .WithMany(x => x.StavkeRezervacije)
                .HasForeignKey(x => x.SobaId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasMany(x => x.Gosti)
                .WithMany(x => x.StavkeRezervacije)
                .UsingEntity("stavka_rezervacije_gost");
            entity.HasMany(x => x.Usluge)
                .WithMany(x => x.StavkeRezervacije)
                .UsingEntity("stavka_rezervacije_usluga");
        });

        modelBuilder.Entity<Placanje>(entity =>
        {
            entity.HasKey(x => x.IdPlacanje);
            entity.Property(x => x.Status).IsRequired().HasMaxLength(50);
            entity.Property(x => x.NacinPlacanja).IsRequired().HasMaxLength(50);
            entity.HasOne(x => x.Rezervacija)
                .WithMany(x => x.Placanja)
                .HasForeignKey(x => x.RezervacijaId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Proizvod>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.Naziv).IsUnique();
            entity.Property(x => x.Naziv).IsRequired().HasMaxLength(100);
            entity.Property(x => x.Cena).IsRequired();
        });
    }
}
