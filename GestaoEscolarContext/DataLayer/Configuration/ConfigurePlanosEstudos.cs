using GestaoEscolarModelo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestaoEscolarContext.DataLayer.Configuration;

public class ConfigurePlanosEstudos : IEntityTypeConfiguration<PlanoEstudo>
{
    public void Configure(EntityTypeBuilder<PlanoEstudo> entity)
    {
        //composite primary key for Nota
        entity.HasKey(pn => new { pn.DisciplinaId, pn.CursoId });

        //seed intial data
        entity.HasData(
            new PlanoEstudo { CursoId = 1, DisciplinaId = 1, Ano = 10 }
            );

    }
}
