using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestaoEscolarModelo.Models;

public abstract class Pessoa
{

    [StringLength(50, ErrorMessage = "Tamanho maximo de 50 caracteres")]
    public abstract string Nome { get; set; }

    [Display(Name = "Número do Cartão de Cidadão")]
    [Required(ErrorMessage = "Inserir o número do cartão")]
    [MaxLength(8, ErrorMessage = "Número do cartão de cidadão errado")]
    public int NumCC { get; set; }

    [Display(Name = "Data de Nascimento")]
    [DataType(DataType.Date)]
    [Required(ErrorMessage = "Inserir a data de nascimento")]
    public abstract DateTime DataNascimento { get; set; }

    [Display(Name = "Telemóvel")]
    [DataType(DataType.PhoneNumber)]
    public int Telemovel { get; set; }

    [ForeignKey("MoradaId")]
    public int MoradaId { get; set; }
    public virtual Morada Morada { get; set; } = null!;

}