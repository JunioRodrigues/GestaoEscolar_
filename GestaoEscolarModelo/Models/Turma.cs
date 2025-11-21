using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestaoEscolarModelo.Models
{
    public class Turma
    {
        public Turma()
        {
            Alunos = new List<Aluno>();
        }

        public int TurmaId { get; set; }

        [Display(Name = "Sigla da turma")]
        [Required(ErrorMessage = "Inserir a sigla da turma")]
        public string Sigla { get; set; } = string.Empty;

        [Range(10, 12)]
        [Required(ErrorMessage = "Inserir o ano da turma")]
        public int Ano { get; set; }

        public int CursoId { get; set; }
        public virtual Curso Curso { get; set; } = null!;

        [ForeignKey("ProfessorId")]
        public int ProfessorId { get; set; }
        [Display(Name = "Diretor de Turma")]
        public virtual Professor Professor { get; set; } = null!;

        public virtual ICollection<Aluno> Alunos { get; set; }
    }
}
