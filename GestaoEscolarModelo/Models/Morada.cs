using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestaoEscolarModelo.Models;

public class Morada
{
    public Morada()
    {
        Pessoas = new List<Pessoa>();
    }

    public int MoradaId { get; set; }

    [Display(Name = "Morada")]
    [Required(ErrorMessage = "Morada")]
    public string Nome { get; set; } = string.Empty;

    [ForeignKey("CodigoPostalId")]
    public int CodigoPostalId { get; set; }
    public virtual CodigoPostal CodigoPostal { get; set; } = null!;

    public virtual ICollection<Pessoa> Pessoas { get; set; }

}
