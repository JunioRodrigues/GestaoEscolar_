using GestaoEscolarModelo.Enum;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestaoEscolarModelo.Models
{
    public class Disciplina
    {
        public Disciplina()
        {
            Notas = new List<Nota>();
            PlanoEstudos = new List<PlanoEstudo>();
            Professores = new List<Professor>();
        }

        public int DisciplinaId { get; set; }

        [Display(Name = "Nome da disciplina")]
        [Required(ErrorMessage = "Inserir o nome da disciplina")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "Inserir a categoria da disciplina")]
        public CategoriaDisciplina Categoria { get; set; }

        public virtual ICollection<Nota> Notas { get; set; }

        public virtual ICollection<PlanoEstudo> PlanoEstudos { get; set; }

        [ForeignKey("ProfessorId")]
        public virtual ICollection<Professor> Professores { get; set; }
    }
}
