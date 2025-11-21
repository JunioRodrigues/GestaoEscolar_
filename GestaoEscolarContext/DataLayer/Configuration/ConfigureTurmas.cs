using GestaoEscolarModelo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestaoEscolarContext.DataLayer.Configuration;

public class ConfigureTurmas : IEntityTypeConfiguration<Turma>
{
    public void Configure(EntityTypeBuilder<Turma> entity)
    {
        // remove cascanding delete with Professor
        // this not allow to delete Professor to lost accidentally data
        entity.HasOne(t => t.Professor)
            .WithMany(t => t.Turmas)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasData(
            new Turma { TurmaId = 1, Sigla = "MEC", Ano = 10, ProfessorId = 1, CursoId = 1 }
            );
    }
}
