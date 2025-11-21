using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestaoEscolarModelo.Models
{
    public partial class Nota
    {
        [ForeignKey("AlunoId")]
        public int AlunoId { get; set; }
        public virtual Aluno Aluno { get; set; } = null!;

        [ForeignKey("DisciplinaId")]
        public int DisciplinaId { get; set; }
        public virtual Disciplina Disciplina { get; set; } = null!;

        [Display(Name = "Nota 1º Teste")]
        [Required(ErrorMessage = "Inserir a nota")]
        public double Nota1 { get; set; }

        [Display(Name = "Nota 2º Teste")]
        [Required(ErrorMessage = "Inserir a nota")]
        public double Nota2 { get; set; }

        [Display(Name = "Nota 3º Teste")]
        [Required(ErrorMessage = "Inserir a nota")]
        public double Nota3 { get; set; }

    }
}
