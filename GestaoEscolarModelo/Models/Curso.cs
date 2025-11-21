using System.ComponentModel.DataAnnotations;

namespace GestaoEscolarModelo.Models
{
    public class Curso
    {
        public Curso()
        {
            Turmas = new List<Turma>();
            PlanosEstudos = new List<PlanoEstudo>();
        }

        public int CursoId { get; set; }

        [Display(Name = "Nome do curso")]
        [Required(ErrorMessage = "Inserir o nome do curso")]
        public string Nome { get; set; } = string.Empty;

        [Display(Name = "Sigla")]
        [Required(ErrorMessage = "Inserir a sigla do curso")]
        [StringLength(3, ErrorMessage = "Máximo de 3 caracteres")]
        public string Sigla { get; set; } = string.Empty;

        public virtual ICollection<Turma> Turmas { get; set; }
        public virtual ICollection<PlanoEstudo> PlanosEstudos { get; set; }

    }
}
