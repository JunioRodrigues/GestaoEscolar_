using System.ComponentModel.DataAnnotations;

namespace GestaoEscolarModelo.Models;

public class CodigoPostal
{
    public CodigoPostal()
    {
        Moradas = new List<Morada>();
    }

    public int CodigoPostalId { get; set; }

    [Display(Name = "Código Postal")]
    [RegularExpression(@"^\d{5}-?\d{3}$", ErrorMessage = "Código postal errado")]
    [Required(ErrorMessage = "Inserir o código postal")]
    public string CP { get; set; } = string.Empty;

    public string Freguesia { get; set; } = string.Empty;

    public int LocalidadeId { get; set; }
    public virtual Localidade Localidade { get; set; } = null!;

    public virtual ICollection<Morada> Moradas { get; set; }
}
