using GestaoEscolarModelo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestaoEscolarContext.DataLayer.Configuration;

public class ConfigureCodigosPostais : IEntityTypeConfiguration<CodigoPostal>
{
    public void Configure(EntityTypeBuilder<CodigoPostal> entity)
    {
        //seed initial data
        entity.HasData(
            new CodigoPostal { CodigoPostalId = 1, CP = "4430-121", Freguesia = "Mafamude", LocalidadeId = 1 },
            new CodigoPostal { CodigoPostalId = 2, CP = "4430-330", Freguesia = "Vila de Andorinho", LocalidadeId = 1 }
            );
    }
}
