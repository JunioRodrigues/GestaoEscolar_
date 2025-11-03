using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestaoEscolarModelo.Models
{
    public class Professor : Pessoa
    {
        public Professor()
        {
            Disciplinas = new List<Disciplina>();
            Turmas = new List<Turma>();
        }

        public int ProfessorId { get; set; }

        [Display(Name = "Nome do aluno")]
        [Required(ErrorMessage = "Inserir o nome do aluno")]
        public override string Nome { get; set; } = string.Empty;

        public override DateTime DataNascimento { get; set ; }

        [ForeignKey("DisciplinaId")]
        public virtual ICollection<Disciplina> Disciplinas { get; set; }
        public virtual ICollection<Turma> Turmas { get; set; }

    }
}
