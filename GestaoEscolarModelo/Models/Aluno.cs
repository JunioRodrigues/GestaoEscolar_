using GestaoEscolarModelo.Validators;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestaoEscolarModelo.Models
{
    public class Aluno : Pessoa
    {
        public Aluno()
        {
            Notas = new List<Nota>();
        }

        public int AlunoId { get; set; }

        [Display(Name = "Nome do aluno")]
        [Required(ErrorMessage = "Inserir o nome do aluno")]
        public override string Nome { get; set; } = string.Empty;

        [IdadeMinima(15, ErrorMessage = "A idade minima de inscrição é de 15 anos")]
        public override DateTime DataNascimento { get; set; }

        [ForeignKey("TurmaId")]
        public int TurmaId { get; set; }
        public virtual Turma Turma { get; set; } = null!;

        public virtual ICollection<Nota> Notas { get; set; }

    }
}
