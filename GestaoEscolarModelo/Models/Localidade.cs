using System.ComponentModel.DataAnnotations;

namespace GestaoEscolarModelo.Models;

public class Localidade
{
    public Localidade()
    {
        CodigosPostais = new List<CodigoPostal>();
    }

    public int LocalidadeId { get; set; }

    [Display(Name = "Nome")]
    [Required(ErrorMessage = "Inserir o nome da localidade")]
    public string Nome { get; set; } = string.Empty;

    public virtual ICollection<CodigoPostal> CodigosPostais { get; set; }
}
