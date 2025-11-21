using GestaoEscolarContext.DataLayer.Configuration;
using GestaoEscolarModelo.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GestaoEscolarContext.DataLayer;

// Ver pagina 446
public class EscolaContext : IdentityDbContext<User>
{
    public EscolaContext(DbContextOptions<EscolaContext> options) : base(options)
    {
    }

    public DbSet<Aluno> Alunos { get; set; }
    public DbSet<Curso> Cursos { get; set; }
    public DbSet<Disciplina> Disciplinas { get; set; }
    public DbSet<Nota> Notas { get; set; }
    public DbSet<Professor> Professores { get; set; }
    public DbSet<Turma> Turmas { get; set; }
    public DbSet<PlanoEstudo> PlanoEstudos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // call map base of Identity
        base.OnModelCreating(modelBuilder);

        // This ignore map entity and this not will try require the PK for her.
        modelBuilder.Ignore<Pessoa>();
        //modelBuilder.Ignore<User>();

        modelBuilder.ApplyConfiguration(new ConfigureLocalidades());
        modelBuilder.ApplyConfiguration(new ConfigureCodigosPostais());
        modelBuilder.ApplyConfiguration(new ConfigureNotas());
        modelBuilder.ApplyConfiguration(new ConfigurePlanosEstudos());
        modelBuilder.ApplyConfiguration(new ConfigureTurmas());
        modelBuilder.ApplyConfiguration(new ConfigureAlunos());
        modelBuilder.ApplyConfiguration(new ConfigureCursos());
        modelBuilder.ApplyConfiguration(new ConfigureDisciplinas());
        modelBuilder.ApplyConfiguration(new ConfigureProfessores());
        modelBuilder.ApplyConfiguration(new ConfigureMoradas());
        modelBuilder.ApplyConfiguration(new ConfigureDisciplinaProfessores());
    }

    //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    //{
    //    optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb; Database=GestaoEscolar;Trusted_Connection=True;MultipleActiveResultSets=true");
    //}
}
