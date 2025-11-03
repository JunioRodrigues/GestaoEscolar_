using GestaoEscolarModelo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestaoEscolarContext.DataLayer.Configuration;

public class ConfigureAlunos : IEntityTypeConfiguration<Aluno>
{
    public void Configure(EntityTypeBuilder<Aluno> entity)
    {
        // remove cascanding delete with Turma
        // this not allow to delete Turma to lost accidentally data
        entity.HasOne(a => a.Turma).WithMany(t => t.Alunos).HasForeignKey(a => a.TurmaId).OnDelete(DeleteBehavior.Restrict);

        //seed initial data
        entity.HasData(
            new Aluno { AlunoId = 1, Nome = "José António", DataNascimento = new DateTime(1991, 10, 01), MoradaId = 1, NumCC = 85245123, Telemovel = 919999999, TurmaId = 1 }
            );
    }
}
