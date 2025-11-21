using GestaoEscolarModelo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestaoEscolarContext;

public class ConfigureDisciplinaProfessores : IEntityTypeConfiguration<Disciplina>
{
    public void Configure(EntityTypeBuilder<Disciplina> entity)
    {

        // configure many-to-many
        // The dictionary allow to define the name of the table
        entity.HasMany(d => d.Professores).WithMany(p => p.Disciplinas).UsingEntity<Dictionary<string, object>>(
            "DisciplinaProfessores",
            dp => dp.HasOne<Professor>().WithMany().HasForeignKey("ProfessorId"),
            dp => dp.HasOne<Disciplina>().WithMany().HasForeignKey("DisciplinaId"))
            .HasData(
            new { DisciplinaId = 1, ProfessorId = 1 }
            );
    }
}
