using GestaoEscolarModelo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestaoEscolarContext.DataLayer.Configuration;

public class ConfigureNotas : IEntityTypeConfiguration<Nota>
{
    public void Configure(EntityTypeBuilder<Nota> entity)
    {
        //composite primary key for Nota
        entity.HasKey(n => new { n.DisciplinaId, n.AlunoId });

        // seed intial data
        entity.HasData(
            new Nota { AlunoId = 1, DisciplinaId = 1, Nota1 = 15, Nota2 = 13, Nota3 = 10 }
            );

    }
}
