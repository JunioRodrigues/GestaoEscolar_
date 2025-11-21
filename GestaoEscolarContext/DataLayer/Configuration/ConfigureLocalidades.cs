using GestaoEscolarModelo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestaoEscolarContext.DataLayer.Configuration;

public class ConfigureLocalidades : IEntityTypeConfiguration<Localidade>
{
    public void Configure(EntityTypeBuilder<Localidade> entity)
    {
        // seed inital data
        entity.HasData(
            new Localidade { LocalidadeId = 1, Nome = "Vila Nova de Gaia" }
            );
    }
}
