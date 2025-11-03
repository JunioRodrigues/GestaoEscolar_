using GestaoEscolarModelo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using GestaoEscolarModelo.Enum;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace GestaoEscolarContext.DataLayer.Configuration;

public class ConfigureDisciplinas : IEntityTypeConfiguration<Disciplina>
{
    public void Configure(EntityTypeBuilder<Disciplina> entity)
    {

        var categoriaDisciplina = new EnumToStringConverter<CategoriaDisciplina>();

        // This configuration allow to see the name of the enum values in the table.
        entity.Property(d => d.Categoria).HasConversion(categoriaDisciplina);

        //seed intial data
        entity.HasData(
            new Disciplina { DisciplinaId = 1, Nome = "Matemáica", Categoria = CategoriaDisciplina.Cientifica }
            );
    }
}
