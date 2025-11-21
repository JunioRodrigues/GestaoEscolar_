using System.ComponentModel.DataAnnotations;

namespace GestaoEscolarModelo.Enum;

public enum CategoriaDisciplina
{

    Sociocultural,

    [Display(Name = "Científica")]
    Cientifica,

    [Display(Name = "Tecnológica")]
    Tecnologica
}
