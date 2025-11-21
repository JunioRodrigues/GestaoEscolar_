using GestaoEscolarModelo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestaoEscolarContext.DataLayer.Configuration;

public class ConfigureProfessores : IEntityTypeConfiguration<Professor>
{
    public void Configure(EntityTypeBuilder<Professor> entity)
    {
        // this allow to change the name Id in the table
        entity.HasKey(p => p.ProfessorId);

        // seed intial data
        entity.HasData(
            new Professor { ProfessorId = 1, Nome = "António Alberto", DataNascimento = new DateTime(1950, 05, 15), NumCC = 85398415, MoradaId = 2 }
            );
    }
}
