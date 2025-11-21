using GestaoEscolarModelo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestaoEscolarContext.DataLayer.Configuration;

public class ConfigureCursos : IEntityTypeConfiguration<Curso>
{
    public void Configure(EntityTypeBuilder<Curso> entity)
    {

        // seed initial data
        entity.HasData(
            new Curso { CursoId = 1, Nome = "Mecatrónica", Sigla = "MEC" }
            );
    }
}
