using GestaoEscolarModelo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestaoEscolarContext.DataLayer.Configuration;

public class ConfigureMoradas : IEntityTypeConfiguration<Morada>
{
    public void Configure(EntityTypeBuilder<Morada> entity)
    {
        //seed inital data
        entity.HasData(
            new Morada { MoradaId = 1, Nome = "Rua José Rocha 254, 4º Direito Tras", CodigoPostalId = 1 },
            new Morada { MoradaId = 2, Nome = "Rua de Macau, 500, R/C", CodigoPostalId = 2 }
            );
    }
}
