using AlwaysPet.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace AlwaysPet.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Tutor> Tutores => Set<Tutor>();
    public DbSet<Pet> Pets => Set<Pet>();
    public DbSet<Clinica> Clinicas => Set<Clinica>();
    public DbSet<Consulta> Consultas => Set<Consulta>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Tutor>()
            .HasIndex(t => t.Email)
            .IsUnique();

        modelBuilder.Entity<Pet>()
            .HasOne(p => p.Tutor)
            .WithMany(t => t.Pets)
            .HasForeignKey(p => p.TutorId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Consulta>()
            .HasOne(c => c.Pet)
            .WithMany(p => p.Consultas)
            .HasForeignKey(c => c.PetId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Consulta>()
            .HasOne(c => c.Clinica)
            .WithMany(cl => cl.Consultas)
            .HasForeignKey(c => c.ClinicaId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Tutor>().HasData(
            new Tutor { Id = 1, Nome = "Felipe Wiclif Leal da Silva", Email = "felipe@alwayspet.com", Telefone = "11999990001", DataCadastro = new DateTime(2026, 5, 24) },
            new Tutor { Id = 2, Nome = "Marissol Maria Dias da Silva", Email = "marissol@alwayspet.com", Telefone = "11999990002", DataCadastro = new DateTime(2026, 5, 24) }
        );

        modelBuilder.Entity<Pet>().HasData(
            new Pet { Id = 1, TutorId = 1, Nome = "Thor", Especie = "Cachorro", Raca = "Golden Retriever", Idade = 4, Status = "ATIVO" },
            new Pet { Id = 2, TutorId = 2, Nome = "Mel", Especie = "Cachorro", Raca = "Shih Tzu", Idade = 6, Status = "TRATAMENTO" }
        );

        modelBuilder.Entity<Clinica>().HasData(
            new Clinica { Id = 1, Nome = "Clyvo Vet Paulista", Cidade = "São Paulo", Especialidade = "Clínica Geral", Telefone = "1130001000" },
            new Clinica { Id = 2, Nome = "Clyvo Vet Jardins", Cidade = "São Paulo", Especialidade = "Dermatologia", Telefone = "1130002000" }
        );

        modelBuilder.Entity<Consulta>().HasData(
            new Consulta { Id = 1, PetId = 1, ClinicaId = 1, DataConsulta = new DateTime(2026, 5, 1), Tipo = "CHECKUP", Valor = 180, Observacao = "Acompanhamento preventivo" },
            new Consulta { Id = 2, PetId = 2, ClinicaId = 2, DataConsulta = new DateTime(2026, 5, 3), Tipo = "RETORNO", Valor = 90, Observacao = "Retorno dermatológico" }
        );
    }
}
