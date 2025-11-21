using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestaoEscolarModelo.Models;

public class PlanoEstudo
{
    [ForeignKey("CursoId")]
    public int CursoId { get; set; }
    public virtual Curso Curso { get; set; } = null!;

    [ForeignKey("DisciplinaId")]
    public int DisciplinaId { get; set; }
    public virtual Disciplina Disciplina { get; set; } = null!;

    [Display(Name = "Ano Escolar")]
    [Required(ErrorMessage = "Inserir o ano lectivo")]
    [Range(10, 12, ErrorMessage = "O lectivo corresponde ao ensino secundário. Entre o 10º e o 12º ano ")]
    public int Ano { get; set; }
}
